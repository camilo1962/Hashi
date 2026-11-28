#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class HashiRecordsCheck
{
    [MenuItem("Tools/Hashi/Verificar records y rendicion")]
    public static void Check()
    {
        string dir=Path.Combine(Path.GetTempPath(),"HashiRecordsTest_"+Guid.NewGuid().ToString("N"));
        try{
            var store=new HashiProgressStore(dir);
            var first=HashiProgressStore.MakeProgress(0,0,Simple(2,2));
            Solve(first); HashiProgressStore.CountSolvedOnce(first); store.Save(first);
            Require(first.currentStreak==1 && first.bestStreak==1 && first.scoreCounted,"Primera victoria o victoria duplicada");
            var loaded=store.Load(0);
            HashiProgressStore.CountSolvedOnce(loaded);
            Require(loaded.currentStreak==1,"La reapertura duplicó la victoria");
            var second=store.Next(loaded,1234,500,100000);
            Require(second.currentStreak==1 && second.bestStreak==1 && !second.scoreCounted,"El avance no conservó la racha");
            Solve(second); store.Save(second);
            Require(store.Load(0).currentStreak==2 && store.Load(0).bestStreak==2,"Segunda victoria");
            // Un reinicio del tablero resuelto no debe permitir sumar el mismo tablero dos veces.
            var replay=store.Load(0); replay.solved=false; replay.bridges.Clear();
            Solve(replay); Require(replay.currentStreak==2 && replay.bestStreak==2,"Repetir el mismo puzle duplicó el récord");
            var next=store.Next(store.Load(0),5678,500,100000);
            int level=next.levelIndex, hints=next.hintsRemaining;
            next.currentStreak=0; store.Save(next); // Mismo cambio transaccional que la rendición.
            var resumed=store.Load(0);
            Require(resumed.currentStreak==0 && resumed.bestStreak==2 && resumed.levelIndex==level && resumed.hintsRemaining==hints,"Rendición o reanudación");
            Solve(resumed);store.Save(resumed);
            Require(store.Load(0).currentStreak==1 && store.Load(0).bestStreak==2,"Nueva racha tras rendirse");
            var fresh=store.StartNew(0,42,500,100000);
            Require(fresh.currentStreak==0 && fresh.bestStreak==2 && fresh.levelIndex==0,"Empezar de nuevo no conservó el récord");
            Require(store.Load(1)==null,"Se modificó otra dificultad");
            // Partidas anteriores no llevan la racha y un nivel ya resuelto no se cuenta retroactivamente.
            var old=HashiProgressStore.MakeProgress(1,0,Simple(7,4));
            Solve(old); old.formatVersion=3; store.Save(old);
            var migrated=store.Load(1);
            Require(migrated.formatVersion==4 && migrated.currentStreak==0 && migrated.bestStreak==0 && migrated.scoreCounted,"Migración de partida anterior");
            HashiProgressStore.CountSolvedOnce(migrated);
            Require(migrated.currentStreak==0,"Se contó una victoria anterior a la actualización");
            bool rejected=false;
            try { HashiProgressStore.CountSolvedOnce(fresh); } catch(InvalidOperationException){rejected=true;}
            Require(rejected,"Se contó un puzle sin resolver");
            Debug.Log("Hashi: rachas, récords, victoria única, rendición y reanudación superadas (directorio temporal).");
            EditorUtility.DisplayDialog("Hashi","Pruebas de récords y rendición superadas. Comprueba también los controles en Play y Android.","Aceptar");
        }catch(Exception e){Debug.LogException(e);EditorUtility.DisplayDialog("Hashi","La prueba falló. Revisa la consola.\n"+e.Message,"Aceptar");}
        finally{try{if(Directory.Exists(dir))Directory.Delete(dir,true);}catch(Exception e){Debug.LogWarning(e.Message);}}
    }
    private static MapData Simple(int w,int h){var data=new int[w,h];data[0,0]=1;data[1,0]=1;return new MapData(data,"Prueba");}
    private static void Solve(HashiProgress p){
        List<HashiLevelGenerator.SolutionBridge> solution;
        Require(HashiSolutionCounter.FindUnique(HashiProgressStore.ToMapData(p),out solution,100000)==HashiSolutionCounter.Outcome.Unique,"No se pudo resolver la prueba");
        p.bridges.Clear();foreach(var e in solution)p.bridges.Add(new HashiSavedBridge(e.x1,e.y1,e.x2,e.y2,e.count));
        p.hasHintError=false;p.solved=true;HashiProgressStore.CountSolvedOnce(p);
    }
    private static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
}
#endif
