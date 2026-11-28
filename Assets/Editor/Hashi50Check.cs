#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class Hashi50Check
{
    [MenuItem("Tools/Hashi/Verificar progresion de 50")]
    public static void Check()
    {
        string dir=Path.Combine(Path.GetTempPath(),"Hashi50Test_"+Guid.NewGuid().ToString("N"));
        try{
            for(int d=0;d<4;d++){
                int previous=-1; var stages=new HashSet<int>();
                for(int i=0;i<100;i++){
                    int stage=HashiLevelGenerator.StageForLevel(d,i);
                    Require(stage>=previous,"El tamaño retrocedió"); previous=stage; stages.Add(stage);
                }
                Require(stages.Count==HashiLevelGenerator.SizeCount(d),"Falta un tamaño");
                Require(HashiLevelGenerator.StageForLevel(d,49)==HashiLevelGenerator.SizeCount(d)-1,"Nivel 50 sin tamaño máximo");
                Require(HashiLevelGenerator.BoardSize(d,50)==HashiLevelGenerator.BoardSize(d,49),"Nivel 51 incorrecto");
            }
            var a=new MapData(new int[,]{{1,0},{1,0}});
            var b=new MapData(new int[,]{{0,0},{1,1}});
            Require(HashiPuzzleKey.FromMap(a)==HashiPuzzleKey.FromMap(b),"Los giros y reflejos deben coincidir");
            var old=HashiProgressStore.MakeProgress(0,4,TwoNodeMap(6,4));
            old.formatVersion=1; old.bridges.Add(new HashiSavedBridge(0,0,1,0,1)); old.solved=true; old.hintsRemaining=2;
            var store=new HashiProgressStore(dir); store.Save(old);
            var loaded=store.Load(0);
            Require(loaded.formatVersion==4 && loaded.levelIndex==4 && loaded.solved && loaded.hintsRemaining==0 && loaded.bridges.Count==1,"Migración de partida previa");
            var continued=store.Next(loaded,191,500,100000);
            Require(continued.levelIndex==5 && continued.map.width==6 && continued.map.height==4,"La partida migrada redujo el tamaño");
            Require(continued.puzzleKeys.Count==2 && continued.hintsRemaining==3,"Historial o pistas al avanzar");
            var m=HashiProgressStore.MakeProgress(0,49,TwoNodeMap(6,4));
            m.bridges.Add(new HashiSavedBridge(0,0,1,0,1)); m.solved=true; store.Save(m);
            Require(HashiProgressStore.IsMilestone(store.Load(0)),"No se detectó el hito 50");
            var after=store.Next(store.Load(0),321,500,100000);
            Require(after.levelIndex==50 && after.map.width==6 && after.map.height==4 && after.puzzleKeys.Count==2,"Avance 50 a 51");
            Require(store.Load(0).levelIndex==50,"No se guardó el nivel 51");
            var used=new HashSet<string>{HashiPuzzleKey.FromMap(a),HashiPuzzleKey.FromMap(new MapData(new int[,]{{2,0},{2,0}}))};
            bool stopped=false;
            try{ HashiLevelGenerator.GenerateUnique(0,0,12,100,10000,0,used); }
            catch(InvalidOperationException){stopped=true;}
            Require(stopped,"Se permitió un tablero repetido al agotar las variantes de 2x2");
            Require(store.Load(0).levelIndex==50,"El fallo de generación cambió el guardado");
            Debug.Log("Hashi: progresión 50/51, migración, historial y bloqueo de repeticiones superados (directorio temporal).");
            EditorUtility.DisplayDialog("Hashi","Pruebas de progresión superadas. Ahora prueba el botón y la navegación en Play y Android.","Aceptar");
        }catch(Exception e){Debug.LogException(e);EditorUtility.DisplayDialog("Hashi","La prueba falló. Consulta la consola.\n"+e.Message,"Aceptar");}
        finally {try {if(Directory.Exists(dir))Directory.Delete(dir,true);}catch(Exception e){Debug.LogWarning(e.Message);}}
    }
    private static MapData TwoNodeMap(int w,int h){var cells=new int[w,h];cells[0,0]=1;cells[1,0]=1;return new MapData(cells,"Prueba");}
    private static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
}
#endif
