#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class HashiHintsMigrationCheck
{
    [MenuItem("Tools/Hashi/Verificar pistas por dificultad")]
    public static void Check()
    {
        string dir=Path.Combine(Path.GetTempPath(),"HashiHintsTest_"+Guid.NewGuid().ToString("N"));
        try{
            var store=new HashiProgressStore(dir);
            for(int d=0;d<4;d++){
                var size=HashiLevelGenerator.BoardSize(d,0);
                var cells=new int[size.x,size.y]; cells[0,0]=2; cells[1,0]=2;
                var map=new MapData(cells,"Pistas test");
                Require(HashiProgressStore.HintsForDifficulty(d)==3+d,"Dotación inicial");
                for(int remaining=0;remaining<=6-d;remaining++){
                    var old=HashiProgressStore.MakeProgress(d,0,map);
                    old.formatVersion=2;
                    old.hintsRemaining=remaining;
                    old.bridges.Add(new HashiSavedBridge(0,0,1,0,1));
                    old.hasHintError=true; old.hintX1=0; old.hintY1=0; old.hintX2=1; old.hintY2=0; old.hintCount=1;
                    store.Save(old);
                    var loaded=store.Load(d);
                    int expected=Math.Max(0,(3+d)-((6-d)-remaining));
                    Require(loaded.formatVersion==4 && loaded.hintsRemaining==expected,"Migración del contador: dificultad "+d+", restantes anteriores "+remaining);
                    Require(loaded.bridges.Count==1 && loaded.hasHintError && loaded.hintCount==1 && loaded.puzzleKeys.Count==1,"Puente, pista roja o historial perdidos");
                    store.Save(loaded);
                    var again=store.Load(d);
                    Require(again.hintsRemaining==expected && again.formatVersion==4,"Migración aplicada más de una vez");
                }
                var fresh=HashiProgressStore.MakeProgress(d,0,map);
                Require(fresh.hintsRemaining==3+d && fresh.formatVersion==4,"Contador en partida nueva");
            }
            // Versión 1 anterior a las pistas: se calcula con la dotación antigua primero.
            var map1=new MapData(new int[,]{{1,0},{1,0}},"Antiguo");
            var v1=HashiProgressStore.MakeProgress(0,0,map1);
            v1.formatVersion=1; v1.hintsInitialized=false;
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir,"difficulty_0.json"),JsonUtility.ToJson(v1,true));
            var migrated=store.Load(0);
            Require(migrated.formatVersion==4 && migrated.hintsRemaining==3 && migrated.puzzleKeys.Count==1,"Migración anterior a las pistas");
            Debug.Log("Hashi: pistas 3/4/5/6 y migración de contadores, puentes, pista roja e historial superadas (directorio temporal).");
            EditorUtility.DisplayDialog("Hashi","Pruebas de pistas y migración superadas en un directorio temporal.","Aceptar");
        }catch(Exception e){Debug.LogException(e);EditorUtility.DisplayDialog("Hashi","La prueba falló. Revisa la consola.\n"+e.Message,"Aceptar");}
        finally{try{if(Directory.Exists(dir)) Directory.Delete(dir,true);}catch(Exception e){Debug.LogWarning(e.Message);}}
    }
    private static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
}
#endif
