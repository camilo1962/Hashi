using System;
using System.Collections.Generic;
using UnityEngine;

// Primer módulo del nuevo generador. No cambia por sí solo los menús ni las partidas.
// El resultado incluye una solución construida, pero NO comprueba si es única.
public static class HashiLevelGenerator
{
    public static readonly string[] DifficultyNames = { "Fácil", "Medio", "Difícil", "Muy difícil" };
    // Un tamaño por nivel, de menor a mayor dentro de cada dificultad.
    private static readonly int[][] Widths = {
        new[] { 2, 3, 4, 5, 6 }, new[] { 7, 8, 9, 10, 11 },
        new[] { 12, 13, 14, 15 }, new[] { 16, 17, 18, 19, 20 }
    };
    private static readonly int[][] Heights = {
        new[] { 2, 3, 3, 4, 4 }, new[] { 4, 4, 5, 5, 5 },
        new[] { 6, 7, 7, 8 }, new[] { 9, 9, 10, 10, 10 }
    };

    [Serializable]
    public class SolutionBridge
    {
        public int x1, y1, x2, y2, count;
        public SolutionBridge(Vector2Int a, Vector2Int b, int count)
        {
            x1 = a.x; y1 = a.y; x2 = b.x; y2 = b.y; this.count = count;
        }
    }

    public class Result
    {
        public MapData map;
        public List<SolutionBridge> solution;
    }

    private struct Edge
    {
        public Vector2Int a, b;
        public int count;
        public Edge(Vector2Int a, Vector2Int b, int count)
        { this.a = a; this.b = b; this.count = count; }
    }

    public static int LevelCount(int difficulty)
    {
        CheckDifficulty(difficulty);
        return 50; // Hito de progresión, no un límite de generación.
    }
    public static int SizeCount(int difficulty) { CheckDifficulty(difficulty); return Widths[difficulty].Length; }
    public static Vector2Int SizeAt(int difficulty, int stage) {
        CheckDifficulty(difficulty);
        if(stage<0 || stage>=SizeCount(difficulty)) throw new ArgumentOutOfRangeException("stage");
        return new Vector2Int(Widths[difficulty][stage],Heights[difficulty][stage]);
    }
    public static int StageForSize(int difficulty, int width, int height) {
        for(int i=0;i<SizeCount(difficulty);i++) if(Widths[difficulty][i]==width && Heights[difficulty][i]==height) return i;
        throw new ArgumentException("Tamaño fuera de la dificultad.");
    }
    // El primer tablero pequeño aparece una vez. Los demás tamaños se reparten hasta el 50.
    public static int StageForLevel(int difficulty, int levelIndex) {
        CheckDifficulty(difficulty);
        if(levelIndex<0) throw new ArgumentOutOfRangeException("levelIndex");
        if(levelIndex==0) return 0;
        if(levelIndex>=49) return SizeCount(difficulty)-1;
        return 1 + ((levelIndex-1)*(SizeCount(difficulty)-1)/49);
    }
    public static Vector2Int LegacySize(int difficulty, int levelIndex) { return SizeAt(difficulty,levelIndex); }
    public static Vector2Int BoardSizeWithFloor(int difficulty, int levelIndex, int minimumStage) {
        if(minimumStage<0 || minimumStage>=SizeCount(difficulty)) throw new ArgumentOutOfRangeException("minimumStage");
        return SizeAt(difficulty,Math.Max(StageForLevel(difficulty,levelIndex),minimumStage));
    }

    public static Vector2Int BoardSize(int difficulty, int levelIndex)
    {
        return BoardSizeWithFloor(difficulty,levelIndex,0);
    }

    public static Result Generate(int difficulty, int levelIndex, int seed, int minimumStage = 0)
    {
        Vector2Int size = BoardSizeWithFloor(difficulty, levelIndex, minimumStage);
        var random = new System.Random(seed);
        var nodes = new List<Vector2Int> { new Vector2Int(random.Next(size.x), random.Next(size.y)) };
        var edges = new List<Edge>();
        var directions = new[] { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down };
        int target = Math.Max(2, Math.Min(size.x * size.y, (int)Math.Round(size.x * size.y * 0.32)));
        int trials = Math.Max(300, target * 100);

        // Primero se construye una red conectada: cada isla nueva se une a una existente.
        for (int attempt = 0; attempt < trials && nodes.Count < target; attempt++)
        {
            Vector2Int a = nodes[random.Next(nodes.Count)];
            Vector2Int direction = directions[random.Next(directions.Length)];
            Vector2Int b = a + direction * random.Next(1, Math.Max(size.x, size.y) + 1);
            if (b.x < 0 || b.y < 0 || b.x >= size.x || b.y >= size.y || nodes.Contains(b)) continue;
            bool blocked = false;
            foreach (var n in nodes) if (ContainsInterior(a, b, n)) { blocked = true; break; }
            if (blocked) continue;
            foreach (var edge in edges)
                if (ContainsInterior(edge.a, edge.b, b) || Conflicts(a, b, edge.a, edge.b))
                { blocked = true; break; }
            if (blocked) continue;
            nodes.Add(b);
            edges.Add(new Edge(a, b, random.Next(1, 3)));
        }
        if (nodes.Count < 2) throw new InvalidOperationException("No fue posible generar un tablero conectado.");

        // Añadir algunos ciclos aporta variedad. Solo une islas visibles entre sí.
        var candidates = new List<Edge>();
        for (int i = 0; i < nodes.Count; i++)
        for (int j = i + 1; j < nodes.Count; j++)
        {
            Vector2Int a = nodes[i], b = nodes[j];
            if (a.x != b.x && a.y != b.y) continue;
            bool blocked = false;
            foreach (var n in nodes) if (ContainsInterior(a, b, n)) { blocked = true; break; }
            if (blocked) continue;
            foreach (var e in edges)
                if ((e.a == a && e.b == b) || (e.a == b && e.b == a)) { blocked = true; break; }
            if (!blocked) candidates.Add(new Edge(a, b, 0));
        }
        for (int i = candidates.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            Edge tmp = candidates[i]; candidates[i] = candidates[j]; candidates[j] = tmp;
        }
        foreach (var candidate in candidates)
        {
            if (random.NextDouble() >= 0.30) continue;
            bool blocked = false;
            foreach (var e in edges)
                if (Conflicts(candidate.a, candidate.b, e.a, e.b)) { blocked = true; break; }
            if (!blocked) edges.Add(new Edge(candidate.a, candidate.b, random.Next(1, 3)));
        }

        int[,] data = new int[size.x, size.y];
        var solution = new List<SolutionBridge>();
        foreach (var e in edges)
        {
            data[e.a.x, e.a.y] += e.count;
            data[e.b.x, e.b.y] += e.count;
            solution.Add(new SolutionBridge(e.a, e.b, e.count));
        }
        return new Result {
            map = new MapData(data, DifficultyNames[difficulty] + " " + (levelIndex + 1)),
            solution = solution
        };
    }

    // Nunca devuelve un mapa ambiguo o no verificado como si fuera único.
    public static Result GenerateUnique(int difficulty, int levelIndex, int seed,
        int maxAttempts = 200, int maxStatesPerAttempt = 100000, int minimumStage = 0, ISet<string> usedPuzzleKeys = null)
    {
        BoardSizeWithFloor(difficulty, levelIndex, minimumStage); // Validar antes de iniciar la búsqueda.
        if (maxAttempts < 1) throw new ArgumentOutOfRangeException("maxAttempts");
        if (maxStatesPerAttempt < 1) throw new ArgumentOutOfRangeException("maxStatesPerAttempt");
        var random = new System.Random(seed);
        for (int i = 0; i < maxAttempts; i++)
        {
            Result result = Generate(difficulty, levelIndex, random.Next(), minimumStage);
            if (usedPuzzleKeys != null && usedPuzzleKeys.Contains(HashiPuzzleKey.FromMap(result.map))) continue;
            if (HashiSolutionCounter.Count(result.map, maxStatesPerAttempt) == HashiSolutionCounter.Outcome.Unique)
                return result;
        }
        throw new InvalidOperationException("No se encontró un tablero nuevo con solución única en el límite de intentos. Puedes volver a intentarlo.");
    }

    private static void CheckDifficulty(int difficulty)
    {
        if (difficulty < 0 || difficulty >= Widths.Length) throw new ArgumentOutOfRangeException("difficulty");
    }
    private static bool Between(int v, int a, int b) { return v > Math.Min(a, b) && v < Math.Max(a, b); }
    private static bool ContainsInterior(Vector2Int a, Vector2Int b, Vector2Int p)
    {
        return (a.x == b.x && p.x == a.x && Between(p.y, a.y, b.y)) ||
               (a.y == b.y && p.y == a.y && Between(p.x, a.x, b.x));
    }
    private static bool Conflicts(Vector2Int a, Vector2Int b, Vector2Int c, Vector2Int d)
    {
        if (a.x == b.x && c.x == d.x)
            return a.x == c.x && Math.Max(Math.Min(a.y, b.y), Math.Min(c.y, d.y)) < Math.Min(Math.Max(a.y, b.y), Math.Max(c.y, d.y));
        if (a.y == b.y && c.y == d.y)
            return a.y == c.y && Math.Max(Math.Min(a.x, b.x), Math.Min(c.x, d.x)) < Math.Min(Math.Max(a.x, b.x), Math.Max(c.x, d.x));
        if (a.x != b.x) { var t = a; a = c; c = t; t = b; b = d; d = t; }
        return Between(a.x, c.x, d.x) && Between(c.y, a.y, b.y);
    }
}
