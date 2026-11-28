#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class HashiTutorialCheck
{
    [MenuItem("Tools/Hashi/Verificar tutorial breve")]
    public static void Check(){
        const string path="Assets/Scenes/Tutorial.unity";Scene scene=SceneManager.GetSceneByPath(path);bool opened=false;
        try{
            if(!scene.IsValid() || !scene.isLoaded){scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);opened=true;}
            HashiTutorial tutorial=null;
            foreach(var root in scene.GetRootGameObjects())if(root.name=="Canvas")tutorial=root.GetComponent<HashiTutorial>();
            Assert(tutorial!=null,"componente");
            Assert(tutorial.safePanel!=null && tutorial.titleText!=null && tutorial.bodyText!=null && tutorial.pageText!=null && tutorial.nextLabel!=null,"referencias de texto");
            Assert(tutorial.previousButton!=null && tutorial.nextButton!=null && tutorial.exitButton!=null,"botones");
            Assert(tutorial.pages!=null && tutorial.pages.Length>0,"páginas");
            foreach(var page in tutorial.pages)Assert(page!=null && !string.IsNullOrWhiteSpace(page.title) && !string.IsNullOrWhiteSpace(page.body),"contenido de página");
            Debug.Log("Hashi: tutorial con "+tutorial.pages.Length+" pantallas y referencias verificadas. Prueba lectura, botones y giro en Play y Android.");
        }catch(Exception e){Debug.LogException(e);}
        finally{if(opened && scene.IsValid() && scene.isLoaded)EditorSceneManager.CloseScene(scene,true);}
    }
    private static void Assert(bool ok,string label){if(!ok)throw new Exception("Hashi: error en "+label);}
}
#endif
