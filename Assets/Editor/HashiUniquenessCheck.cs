#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

public static class HashiUniquenessCheck
{
    [MenuItem("Tools/Hashi/Verificar solucion unica")]
    public static void Check()
    {
        try
        {
            Require(new int[,] { { 2,2 }, { 2,2 } }, HashiSolutionCounter.Outcome.Unique);
            Require(new int[,] { { 3,3 }, { 3,3 } }, HashiSolutionCounter.Outcome.Multiple);
            Require(new int[,] { { 1,1 }, { 1,1 } }, HashiSolutionCounter.Outcome.NoSolution);
            Require(new int[,] { { 1 }, { 1 } }, HashiSolutionCounter.Outcome.Unique);
            Require(new int[,] { { 8 }, { 8 } }, HashiSolutionCounter.Outcome.NoSolution);
            var budgetMap = new MapData(new int[,] { { 3,3 }, { 3,3 } });
            if (HashiSolutionCounter.Count(budgetMap, 1) != HashiSolutionCounter.Outcome.SearchLimit)
                throw new Exception("No se respetó el límite de búsqueda.");
            int tested=0;
            for (int d=0; d<4; d++) for (int stage=0; stage<HashiLevelGenerator.SizeCount(d); stage++)
            {
                int level=FirstLevelForStage(d,stage);
                if (EditorUtility.DisplayCancelableProgressBar("Comprobando Hashi",
                    HashiLevelGenerator.DifficultyNames[d] + " " + (level+1) + "/" + HashiLevelGenerator.LevelCount(d), tested/19f))
                {
                    Debug.Log("Verificación cancelada tras " + tested + " tamaños."); return;
                }
                var result=HashiLevelGenerator.GenerateUnique(d,level,12345,500,100000);
                if(HashiSolutionCounter.Count(result.map,100000) != HashiSolutionCounter.Outcome.Unique)
                    throw new Exception("No se ha confirmado la unicidad en dificultad " + d + ", nivel " + level);
                tested++;
            }
            Debug.Log("Hashi: pruebas conocidas superadas; " + tested + " tamaños con solución única verificada.");
            EditorUtility.DisplayDialog("Hashi", "Pruebas conocidas superadas. " + tested + " tamaños con solución única verificada.", "Aceptar");
        }
        catch (Exception e)
        {
            Debug.LogException(e);
            EditorUtility.DisplayDialog("Hashi", "La prueba falló. Consulta la consola.\n" + e.Message, "Aceptar");
        }
        finally { EditorUtility.ClearProgressBar(); }
    }
    private static int FirstLevelForStage(int difficulty,int stage){
        for(int i=0;i<50;i++) if(HashiLevelGenerator.StageForLevel(difficulty,i)==stage) return i;
        throw new Exception("Falta tamaño en la progresión.");
    }
    private static void Require(int[,] data,HashiSolutionCounter.Outcome expected)
    {
        var actual=HashiSolutionCounter.Count(new MapData(data));
        if(actual!=expected) throw new Exception("Esperado " + expected + ", obtenido " + actual);
    }
}
#endif
