#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class HashiGeneratorCheck
{
    [MenuItem("Tools/Hashi/Verificar generador")]
    public static void Check()
    {
        try
        {
            int tested = 0;
            for (int d = 0; d < 4; d++)
            for (int stage = 0; stage < HashiLevelGenerator.SizeCount(d); stage++)
            for (int seed = 0; seed < 4; seed++)
            {
                int level=FirstLevelForStage(d,stage);
                Validate(HashiLevelGenerator.Generate(d, level, seed), HashiLevelGenerator.BoardSize(d, level));
                tested++;
            }
            Debug.Log("Hashi: " + tested + " tableros validados. No se ha probado la unicidad de solución.");
            EditorUtility.DisplayDialog("Hashi", tested + " tableros validados. La unicidad no se comprueba.", "Aceptar");
        }
        catch (Exception e)
        {
            Debug.LogException(e);
            EditorUtility.DisplayDialog("Hashi", "La verificación falló. Consulte la consola de Unity.\n" + e.Message, "Aceptar");
        }
    }

    private static int FirstLevelForStage(int difficulty,int stage){
        for(int i=0;i<50;i++) if(HashiLevelGenerator.StageForLevel(difficulty,i)==stage) return i;
        throw new Exception("Falta tamaño en la progresión.");
    }
    private static void Validate(HashiLevelGenerator.Result result, Vector2Int size)
    {
        var data = result.map.data;
        Require(data.GetLength(0) == size.x && data.GetLength(1) == size.y, "Tamaño incorrecto");
        var totals = new int[size.x, size.y];
        var neighbours = new Dictionary<Vector2Int, List<Vector2Int>>();
        int nodeCount = 0;
        for (int x = 0; x < size.x; x++) for (int y = 0; y < size.y; y++)
        {
            Require(data[x,y] >= 0 && data[x,y] <= 8, "Valor fuera de rango");
            if (data[x,y] > 0) { nodeCount++; neighbours.Add(new Vector2Int(x,y), new List<Vector2Int>()); }
        }
        Require(nodeCount >= 2, "Muy pocas islas");
        var bridges = result.solution;
        for (int i = 0; i < bridges.Count; i++)
        {
            var e = bridges[i]; var a = new Vector2Int(e.x1,e.y1); var b = new Vector2Int(e.x2,e.y2);
            Require(neighbours.ContainsKey(a) && neighbours.ContainsKey(b) && a != b, "Extremos inválidos");
            Require((a.x == b.x || a.y == b.y) && e.count >= 1 && e.count <= 2, "Puente inválido");
            foreach (var n in neighbours.Keys) Require(!Inside(a,b,n), "Puente atraviesa una isla");
            for (int j = 0; j < i; j++)
            {
                var f = bridges[j]; var c = new Vector2Int(f.x1,f.y1); var d = new Vector2Int(f.x2,f.y2);
                Require(!((a == c && b == d) || (a == d && b == c)), "Pareja duplicada");
                Require(!Cross(a,b,c,d), "Puentes cruzados o solapados");
            }
            totals[a.x,a.y] += e.count; totals[b.x,b.y] += e.count;
            neighbours[a].Add(b); neighbours[b].Add(a);
        }
        var visited = new HashSet<Vector2Int>();
        var queue = new Queue<Vector2Int>();
        foreach (var p in neighbours.Keys) { queue.Enqueue(p); visited.Add(p); break; }
        while (queue.Count > 0)
            foreach (var p in neighbours[queue.Dequeue()]) if (visited.Add(p)) queue.Enqueue(p);
        Require(visited.Count == nodeCount, "Red desconectada");
        for (int x = 0; x < size.x; x++) for (int y = 0; y < size.y; y++)
            Require(totals[x,y] == data[x,y], "La solución no coincide con las pistas");
    }
    private static void Require(bool condition, string message) { if (!condition) throw new Exception(message); }
    private static bool Between(int n,int a,int b) { return n > Math.Min(a,b) && n < Math.Max(a,b); }
    private static bool Inside(Vector2Int a,Vector2Int b,Vector2Int p)
    { return (a.x==b.x && a.x==p.x && Between(p.y,a.y,b.y)) || (a.y==b.y && a.y==p.y && Between(p.x,a.x,b.x)); }
    private static bool Cross(Vector2Int a,Vector2Int b,Vector2Int c,Vector2Int d)
    {
        if(a.x==b.x && c.x==d.x) return a.x==c.x && Math.Max(Math.Min(a.y,b.y),Math.Min(c.y,d.y)) < Math.Min(Math.Max(a.y,b.y),Math.Max(c.y,d.y));
        if(a.y==b.y && c.y==d.y) return a.y==c.y && Math.Max(Math.Min(a.x,b.x),Math.Min(c.x,d.x)) < Math.Min(Math.Max(a.x,b.x),Math.Max(c.x,d.x));
        if(a.x!=b.x){var t=a; a=c; c=t; t=b; b=d; d=t;}
        return Between(a.x,c.x,d.x) && Between(c.y,a.y,b.y);
    }
}
#endif
