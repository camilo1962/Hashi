using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Almacenamiento aislado del modo de generación. No modifica los guardados antiguos.
[Serializable]
public sealed class HashiProgress
{
    public int formatVersion = 4;
    public int currentStreak;
    public int bestStreak;
    public bool scoreCounted;
    public int minimumSizeStage;
    public List<string> puzzleKeys = new List<string>();
    public int difficulty;
    public int levelIndex; // cero = primer nivel
    public bool solved;
    public bool hintsInitialized;
    public int hintsRemaining;
    public bool hasHintError;
    public int hintX1, hintY1, hintX2, hintY2, hintCount;
    public MapJsonObject map;
    public List<HashiSavedBridge> bridges = new List<HashiSavedBridge>();
}

[Serializable]
public sealed class HashiSavedBridge
{
    public int x1, y1, x2, y2, count;
    public HashiSavedBridge(int x1, int y1, int x2, int y2, int count)
    { this.x1=x1; this.y1=y1; this.x2=x2; this.y2=y2; this.count=count; }
}

public sealed class HashiProgressStore
{
    private readonly string directory;
    public HashiProgressStore(string storageDirectory = null)
    {
        directory = storageDirectory ?? Path.Combine(Application.persistentDataPath, "HashiGenerated");
    }
    private string PathFor(int difficulty)
    {
        HashiLevelGenerator.LevelCount(difficulty);
        return Path.Combine(directory, "difficulty_" + difficulty + ".json");
    }

    // Null solo significa que no existe partida; los archivos inválidos causan error.
    public HashiProgress Load(int difficulty)
    {
        string path=PathFor(difficulty), backup=path+".bak";
        if (!File.Exists(path) && !File.Exists(backup)) return null;
        try { return ReadAndValidate(path,difficulty); }
        catch (Exception primary)
        {
            if (File.Exists(backup))
            {
                try
                {
                    var restored=ReadAndValidate(backup,difficulty);
                    Debug.LogWarning("Hashi: recuperada copia de seguridad de la dificultad " + difficulty + ".");
                    return restored;
                }
                catch (Exception secondary)
                { throw new InvalidDataException("No se pudo leer la partida ni su copia de seguridad.", new AggregateException(primary,secondary)); }
            }
            throw new InvalidDataException("No se pudo leer la partida guardada; no se ha reiniciado.",primary);
        }
    }
    private static HashiProgress ReadAndValidate(string path,int difficulty)
    {
        if (!File.Exists(path)) throw new FileNotFoundException("Falta archivo principal",path);
        var data=JsonUtility.FromJson<HashiProgress>(File.ReadAllText(path));
        // Migración de partidas guardadas antes de existir pistas.
        if(data!=null && data.formatVersion==1 && !data.hintsInitialized) { data.hintsInitialized=true; data.hintsRemaining=LegacyHintsForDifficulty(difficulty); }
        Validate(data,difficulty);
        if(data.formatVersion==1){
            // No inventamos el historial de tableros anteriores a esta actualización.
            data.minimumSizeStage=HashiLevelGenerator.StageForSize(difficulty,data.map.width,data.map.height);
            data.formatVersion=2;
            data.puzzleKeys=new List<string> { KeyFor(data.map) };
            Validate(data,difficulty);
        }
        if(data.formatVersion==2){
            // Mantener las pistas ya gastadas al pasar de 6/5/4/3 a 3/4/5/6.
            int used=LegacyHintsForDifficulty(difficulty)-data.hintsRemaining;
            data.hintsRemaining=Math.Max(0,HintsForDifficulty(difficulty)-used);
            data.formatVersion=3;
            Validate(data,difficulty);
        }
        if(data.formatVersion==3){
            // No hay datos históricos para calcular rachas anteriores de forma fiable.
            data.currentStreak=0; data.bestStreak=0;
            data.scoreCounted=data.solved;
            data.formatVersion=4;
            Validate(data,difficulty);
        }
        return data;
    }

    private static int LegacyHintsForDifficulty(int difficulty)
    {
        HashiLevelGenerator.LevelCount(difficulty);
        return 6 - difficulty;
    }
    public static int HintsForDifficulty(int difficulty)
    {
        HashiLevelGenerator.LevelCount(difficulty);
        return 3 + difficulty;
    }

    // Probar generación antes de sustituir el progreso existente.
    public HashiProgress StartNew(int difficulty, int seed, int maxAttempts=500, int maxStates=100000)
    {
        var previous=Load(difficulty);
        var generated=HashiLevelGenerator.GenerateUnique(difficulty,0,seed,maxAttempts,maxStates);
        var progress=MakeProgress(difficulty,0,generated.map);
        if(previous!=null) progress.bestStreak=previous.bestStreak;
        Save(progress); return progress;
    }
    public HashiProgress Next(HashiProgress progress,int seed,int maxAttempts=500,int maxStates=100000)
    {
        Validate(progress, progress.difficulty);
        if (!progress.solved) throw new InvalidOperationException("Todavía no se ha completado el nivel.");
        if(progress.levelIndex==int.MaxValue) throw new InvalidOperationException("Se ha alcanzado el límite de numeración.");
        int next=progress.levelIndex+1;
        var used=new HashSet<string>(progress.puzzleKeys);
        var generated=HashiLevelGenerator.GenerateUnique(progress.difficulty,next,seed,maxAttempts,maxStates,progress.minimumSizeStage,used);
        var newProgress=MakeProgress(progress.difficulty,next,generated.map,progress.puzzleKeys);
        newProgress.currentStreak=progress.currentStreak; newProgress.bestStreak=progress.bestStreak;
        Save(newProgress); return newProgress;
    }
    public static bool IsMilestone(HashiProgress progress)
    { return progress.levelIndex >= HashiLevelGenerator.LevelCount(progress.difficulty)-1; }

    public static HashiProgress MakeProgress(int difficulty,int levelIndex,MapData map,List<string> history=null)
    {
        if(map==null) throw new ArgumentNullException("map");
        int stage=HashiLevelGenerator.StageForSize(difficulty,map.Width(),map.Height());
        var size=HashiLevelGenerator.BoardSizeWithFloor(difficulty,levelIndex,stage);
        if(map.Width()!=size.x || map.Height()!=size.y) throw new ArgumentException("Tamaño de mapa incorrecto.");
        var keys=history==null ? new List<string>() : new List<string>(history);
        string key=HashiPuzzleKey.FromMap(map);
        if(keys.Contains(key)) throw new InvalidOperationException("El tablero ya se había generado en esta partida.");
        keys.Add(key);
        var nodes=new List<NodeJsonObject>();
        for(int x=0;x<size.x;x++) for(int y=0;y<size.y;y++)
            if(map.data[x,y]!=0) nodes.Add(new NodeJsonObject(x,y,map.data[x,y]));
        var progress=new HashiProgress { difficulty=difficulty,levelIndex=levelIndex,
            map=new MapJsonObject(map.name,size.x,size.y,nodes),bridges=new List<HashiSavedBridge>(),solved=false,
            minimumSizeStage=stage,puzzleKeys=keys,hintsInitialized=true,hintsRemaining=HintsForDifficulty(difficulty) };
        Validate(progress,difficulty); return progress;
    }
    public static MapData ToMapData(HashiProgress progress)
    {
        Validate(progress,progress.difficulty);
        var data=new int[progress.map.width,progress.map.height];
        foreach(var n in progress.map.data) data[n.x,n.y]=n.count;
        return new MapData(data,progress.map.name);
    }
    public void Save(HashiProgress progress)
    {
        if(progress==null) throw new ArgumentNullException("progress");
        Validate(progress,progress.difficulty);
        string path=PathFor(progress.difficulty), temp=path+".tmp", backup=path+".bak";
        Directory.CreateDirectory(directory);
        string json=JsonUtility.ToJson(progress,true);
        File.WriteAllText(temp,json);
        // Conserva el último archivo principal como copia recuperable antes del cambio.
        if(File.Exists(path))
        {
            if(File.Exists(backup)) File.Delete(backup);
            File.Move(path,backup);
        }
        try { File.Move(temp,path); }
        catch
        {
            if(!File.Exists(path) && File.Exists(backup)) File.Copy(backup,path);
            throw;
        }
    }
    public static void Validate(HashiProgress progress,int expectedDifficulty)
    {
        if(progress==null || (progress.formatVersion!=1 && progress.formatVersion!=2 && progress.formatVersion!=3 && progress.formatVersion!=4) || progress.difficulty!=expectedDifficulty)
            throw new InvalidDataException("Datos o versión de partida inválidos.");
        if(progress.formatVersion==4 && (progress.currentStreak<0 || progress.bestStreak<progress.currentStreak))
            throw new InvalidDataException("Racha o récord inválidos.");
        int hintLimit=progress.formatVersion<3 ? LegacyHintsForDifficulty(progress.difficulty) : HintsForDifficulty(progress.difficulty);
        if(!progress.hintsInitialized || progress.hintsRemaining<0 || progress.hintsRemaining>hintLimit)
            throw new InvalidDataException("Contador de pistas inválido.");
        Vector2Int size;
        try { size=progress.formatVersion==1 ? HashiLevelGenerator.LegacySize(progress.difficulty,progress.levelIndex) :
            HashiLevelGenerator.BoardSizeWithFloor(progress.difficulty,progress.levelIndex,progress.minimumSizeStage); }
        catch(Exception e) { throw new InvalidDataException("Dificultad, nivel o tamaño inválidos.",e); }
        if(progress.map==null || progress.map.data==null || progress.bridges==null ||
           progress.map.width!=size.x || progress.map.height!=size.y) throw new InvalidDataException("Mapa de partida inválido.");
        var clues=new Dictionary<Vector2Int,int>();
        foreach(var node in progress.map.data)
        {
            if(node==null || node.x<0 || node.y<0 || node.x>=size.x || node.y>=size.y || node.count<1 || node.count>8)
                throw new InvalidDataException("Isla inválida.");
            var pos=new Vector2Int(node.x,node.y);
            if(clues.ContainsKey(pos)) throw new InvalidDataException("Isla duplicada.");
            clues.Add(pos,node.count);
        }
        if(clues.Count<2) throw new InvalidDataException("La partida necesita al menos dos islas.");
        if(progress.formatVersion>=2){
            if(progress.puzzleKeys==null || progress.puzzleKeys.Count==0) throw new InvalidDataException("Falta el historial de tableros.");
            var keys=new HashSet<string>();
            foreach(string key in progress.puzzleKeys){
                if(key==null || key.Length!=64 || !keys.Add(key)) throw new InvalidDataException("Historial de tableros inválido.");
                foreach(char c in key) if(!((c>='0' && c<='9') || (c>='a' && c<='f'))) throw new InvalidDataException("Clave de tablero inválida.");
            }
            if(!keys.Contains(KeyFor(progress.map))) throw new InvalidDataException("El tablero actual no figura en el historial.");
        }
        var sums=new Dictionary<Vector2Int,int>();
        var adjacency=new Dictionary<Vector2Int,List<Vector2Int>>();
        foreach(var node in clues.Keys) { sums[node]=0; adjacency[node]=new List<Vector2Int>(); }
        for(int i=0;i<progress.bridges.Count;i++)
        {
            var bridge=progress.bridges[i];
            if(bridge==null) throw new InvalidDataException("Puente nulo.");
            Vector2Int a=new Vector2Int(bridge.x1,bridge.y1), b=new Vector2Int(bridge.x2,bridge.y2);
            if(!clues.ContainsKey(a) || !clues.ContainsKey(b) || a==b || (a.x!=b.x && a.y!=b.y) || bridge.count<1 || bridge.count>2)
                throw new InvalidDataException("Puente inválido.");
            foreach(var node in clues.Keys) if(Inside(a,b,node)) throw new InvalidDataException("Un puente atraviesa una isla.");
            for(int j=0;j<i;j++)
            {
                var other=progress.bridges[j]; Vector2Int c=new Vector2Int(other.x1,other.y1), d=new Vector2Int(other.x2,other.y2);
                if ((a==c && b==d) || (a==d && b==c) || Conflict(a,b,c,d))
                    throw new InvalidDataException("Puentes cruzados, solapados o duplicados.");
            }
            sums[a]+=bridge.count; sums[b]+=bridge.count;
            if(sums[a]>clues[a] || sums[b]>clues[b]) throw new InvalidDataException("La isla supera su número de puentes.");
            adjacency[a].Add(b); adjacency[b].Add(a);
        }
        if(progress.hasHintError)
        {
            bool found=false;
            foreach(var edge in progress.bridges)
                if(SamePair(edge.x1,edge.y1,edge.x2,edge.y2,progress.hintX1,progress.hintY1,progress.hintX2,progress.hintY2) && edge.count==progress.hintCount)
                    { found=true; break; }
            if(!found || progress.solved) throw new InvalidDataException("Puente marcado por la pista inválido.");
        }
        if(progress.solved)
        {
            foreach(var node in clues.Keys) if(sums[node]!=clues[node]) throw new InvalidDataException("Nivel marcado como resuelto sin completar las islas.");
            var visited=new HashSet<Vector2Int>(); var queue=new Queue<Vector2Int>();
            foreach(var node in clues.Keys) { visited.Add(node); queue.Enqueue(node); break; }
            while(queue.Count>0) foreach(var node in adjacency[queue.Dequeue()]) if(visited.Add(node)) queue.Enqueue(node);
            if(visited.Count!=clues.Count) throw new InvalidDataException("Nivel marcado como resuelto con red desconectada.");
        }
    }
    // Se llama solo cuando el tablero ya se ha validado como resuelto.
    public static void CountSolvedOnce(HashiProgress progress){
        Validate(progress,progress.difficulty);
        if(!progress.solved) throw new InvalidOperationException("El tablero todavía no está resuelto.");
        if(progress.scoreCounted) return;
        if(progress.currentStreak==int.MaxValue) throw new InvalidOperationException("Límite de racha alcanzado.");
        progress.currentStreak++;
        progress.bestStreak=Math.Max(progress.bestStreak,progress.currentStreak);
        progress.scoreCounted=true;
        Validate(progress,progress.difficulty);
    }
    private static string KeyFor(MapJsonObject map){
        var cells=new int[map.width,map.height];
        foreach(var n in map.data) cells[n.x,n.y]=n.count;
        return HashiPuzzleKey.FromMap(new MapData(cells,map.name));
    }
    public static bool SamePair(int ax,int ay,int bx,int by,int cx,int cy,int dx,int dy)
    { return (ax==cx && ay==cy && bx==dx && by==dy) || (ax==dx && ay==dy && bx==cx && by==cy); }
    private static bool Between(int v,int a,int b) { return v>Math.Min(a,b) && v<Math.Max(a,b); }
    private static bool Inside(Vector2Int a,Vector2Int b,Vector2Int p)
    { return (a.x==b.x && p.x==a.x && Between(p.y,a.y,b.y)) || (a.y==b.y && p.y==a.y && Between(p.x,a.x,b.x)); }
    private static bool Conflict(Vector2Int a,Vector2Int b,Vector2Int c,Vector2Int d)
    {
        if(a.x==b.x && c.x==d.x) return a.x==c.x && Math.Max(Math.Min(a.y,b.y),Math.Min(c.y,d.y))<Math.Min(Math.Max(a.y,b.y),Math.Max(c.y,d.y));
        if(a.y==b.y && c.y==d.y) return a.y==c.y && Math.Max(Math.Min(a.x,b.x),Math.Min(c.x,d.x))<Math.Min(Math.Max(a.x,b.x),Math.Max(c.x,d.x));
        if(a.x!=b.x) { var t=a; a=c; c=t; t=b; b=d; d=t; }
        return Between(a.x,c.x,d.x) && Between(c.y,a.y,b.y);
    }
}
