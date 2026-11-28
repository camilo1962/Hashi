#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class HashiProgressCheck
{
    [MenuItem("Tools/Hashi/Verificar guardado")]
    public static void Check()
    {
        string directory=Path.Combine(Path.GetTempPath(),"HashiProgressTest_"+Guid.NewGuid().ToString("N"));
        try
        {
            var store=new HashiProgressStore(directory);
            Assert(store.Load(0)==null && store.Load(1)==null,"Partidas nuevas no vacías");
            var easy=HashiProgressStore.MakeProgress(0,0,Map(2,2));
            var medium=HashiProgressStore.MakeProgress(1,0,Map(7,4));
            store.Save(easy); store.Save(medium);
            easy.bridges.Add(new HashiSavedBridge(0,0,1,0,1)); store.Save(easy);
            var reopened=new HashiProgressStore(directory);
            Assert(reopened.Load(0).bridges.Count==1,"No se guardó el puente");
            Assert(reopened.Load(1).bridges.Count==0,"Las dificultades no están aisladas");
            var restored=reopened.Load(0); restored.solved=true; store.Save(restored);
            Assert(reopened.Load(0).solved,"No se conservó el estado resuelto");
            var next=store.Next(restored,1243,500,100000);
            Assert(next.levelIndex==1 && next.map.width==3 && next.map.height==3 && !next.solved,"Progresión incorrecta");
            Assert(reopened.Load(1).levelIndex==0,"La progresión cambió otra dificultad");
            var isolated=HashiProgressStore.MakeProgress(0,0,new MapData(new int[,] { {1,1},{1,1} }));
            isolated.bridges.Add(new HashiSavedBridge(0,0,1,0,1));
            isolated.bridges.Add(new HashiSavedBridge(0,1,1,1,1)); isolated.solved=true;
            bool rejected=false;
            try { HashiProgressStore.Validate(isolated,0); } catch(InvalidDataException) { rejected=true; }
            Assert(rejected,"Se aceptó una red resuelta pero desconectada");
            // Se recupera el estado previo sin tocar ningún guardado real.
            File.WriteAllText(Path.Combine(directory,"difficulty_0.json"),"{ texto inválido");
            Assert(reopened.Load(0).solved,"No se recuperó la copia de seguridad");
            Debug.Log("Hashi: pruebas de guardado, reanudación, aislamiento, avance y recuperación superadas (directorio temporal).");
            EditorUtility.DisplayDialog("Hashi", "Pruebas de guardado superadas en un directorio temporal.", "Aceptar");
        }
        catch(Exception e)
        {
            Debug.LogException(e);
            EditorUtility.DisplayDialog("Hashi", "La prueba falló. Consulta la consola.\n"+e.Message,"Aceptar");
        }
        finally
        {
            try { if(Directory.Exists(directory)) Directory.Delete(directory,true); }
            catch(Exception e) { Debug.LogWarning("No se pudo borrar la carpeta temporal de prueba: "+e.Message); }
        }
    }
    private static MapData Map(int width,int height)
    {
        var data=new int[width,height]; data[0,0]=1; data[1,0]=1; return new MapData(data,"Prueba");
    }
    private static void Assert(bool condition,string message) { if(!condition) throw new Exception(message); }
}
#endif
