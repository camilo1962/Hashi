#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class HashiHintsCheck
{
    [MenuItem("Tools/Hashi/Verificar pistas")]
    public static void Check()
    {
        string dir=Path.Combine(Path.GetTempPath(),"HashiHintTest_"+Guid.NewGuid().ToString("N"));
        try
        {
            Assert(HashiProgressStore.HintsForDifficulty(0)==6 && HashiProgressStore.HintsForDifficulty(1)==5 &&
                   HashiProgressStore.HintsForDifficulty(2)==4 && HashiProgressStore.HintsForDifficulty(3)==3,"Límites incorrectos");
            List<HashiLevelGenerator.SolutionBridge> solution;
            var unique=new MapData(new int[,] { {1},{1} });
            Assert(HashiSolutionCounter.FindUnique(unique,out solution)==HashiSolutionCounter.Outcome.Unique && solution.Count==1 && solution[0].count==1,"Solución única incorrecta");
            var ambiguous=new MapData(new int[,] { {3,3},{3,3} });
            Assert(HashiSolutionCounter.FindUnique(ambiguous,out solution)==HashiSolutionCounter.Outcome.Multiple && solution==null,"No se detectaron soluciones múltiples");
            Assert(HashiSolutionCounter.FindUnique(ambiguous,out solution,1)==HashiSolutionCounter.Outcome.SearchLimit && solution==null,"El límite debe devolver sin solución");
            Directory.CreateDirectory(dir);
            // Partida sin campos de pistas, simulando una versión anterior.
            File.WriteAllText(Path.Combine(dir,"difficulty_0.json"),"{\"formatVersion\":1,\"difficulty\":0,\"levelIndex\":0,\"solved\":false,\"map\":{\"name\":\"Prueba\",\"width\":2,\"height\":2,\"data\":[{\"x\":0,\"y\":0,\"count\":1},{\"x\":1,\"y\":0,\"count\":1}]},\"bridges\":[]}");
            var store=new HashiProgressStore(dir); var old=store.Load(0);
            Assert(old.hintsInitialized && old.hintsRemaining==6,"Migración incorrecta");
            old.hintsRemaining--; old.bridges.Add(new HashiSavedBridge(0,0,1,0,1));
            old.hasHintError=true; old.hintX1=0; old.hintY1=0; old.hintX2=1; old.hintY2=0; old.hintCount=1;
            store.Save(old);
            var loaded=new HashiProgressStore(dir).Load(0);
            Assert(loaded.hintsRemaining==5 && loaded.hasHintError && loaded.bridges.Count==1,"No se conserva la pista");
            loaded.bridges.Clear(); bool rejected=false;
            try { HashiProgressStore.Validate(loaded,0); } catch(InvalidDataException) { rejected=true; }
            Assert(rejected,"No se rechazó una marca sin puente");
            Debug.Log("Hashi: pruebas de pistas, migración y guardado superadas (directorio temporal).");
            EditorUtility.DisplayDialog("Hashi", "Pruebas de pistas superadas en un directorio temporal.", "Aceptar");
        }
        catch(Exception e){ Debug.LogException(e); EditorUtility.DisplayDialog("Hashi", "Falló la prueba. Consulta la consola.\n"+e.Message,"Aceptar"); }
        finally{ try{ if(Directory.Exists(dir)) Directory.Delete(dir,true); } catch(Exception e){ Debug.LogWarning(e.Message); } }
    }
    private static void Assert(bool condition,string message){ if(!condition) throw new Exception(message); }
}
#endif
