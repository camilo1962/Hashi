#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class HashiResponsiveMenusSetup
{
    [MenuItem("Tools/Hashi/Adaptar menus a horizontal y vertical")]
    public static void Install()
    {
        if(!EditorUtility.DisplayDialog("Hashi", "Se actualizarán las escenas MainMenu y GeneratedSelect existentes, sin recrearlas ni cambiar prefabs. Guarda una copia del proyecto antes de continuar.", "Continuar", "Cancelar")) return;
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        string previous=SceneManager.GetActiveScene().path;
        try {
            InstallScene("Assets/Scenes/MainMenu.unity",true);
            InstallScene("Assets/Scenes/GeneratedSelect.unity",false);
            if(!string.IsNullOrEmpty(previous) && System.IO.File.Exists(previous)) EditorSceneManager.OpenScene(previous,OpenSceneMode.Single);
            EditorUtility.DisplayDialog("Hashi", "Menús adaptados. Prueba en Play horizontal y vertical, incluido el diálogo de reinicio; después comprueba en Android.", "Aceptar");
        } catch(Exception e) { Debug.LogException(e); EditorUtility.DisplayDialog("Hashi", "No se completó la instalación. Revisa la consola. Si se había guardado alguna escena antes del error, restaúrala desde tu copia si lo necesitas.", "Aceptar"); }
    }
    private static void InstallScene(string path,bool main)
    {
        if(!System.IO.File.Exists(path)) throw new Exception("No existe " + path);
        var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
        Canvas canvas=null;
        foreach(var obj in scene.GetRootGameObjects()) {
            var candidate=obj.GetComponent<Canvas>();
            if(candidate!=null && obj.name=="Canvas") {canvas=candidate;break;}
        }
        if(canvas==null) throw new Exception("No se encontró el Canvas de " + path);
        var layout=canvas.GetComponent<HashiResponsiveMenus>();
        if(layout!=null) { Debug.Log("Hashi: " + path + " ya tenía el componente; se conservó su configuración."); }
        else {
            layout=canvas.gameObject.AddComponent<HashiResponsiveMenus>();
            layout.menuKind=main ? HashiResponsiveMenus.MenuKind.MainMenu : HashiResponsiveMenus.MenuKind.GeneratedSelect;
            if(main){
                layout.mainTitle=Required(canvas.transform,"Title");
                layout.mainButtons=Required(canvas.transform,"MainMenu");
                layout.mainTop=Required(canvas.transform,"TopUI");
                layout.mainTopButtons=Required(layout.mainTop,"RightButtons");
            }else{
                layout.generatedMenu=canvas.GetComponent<HashiGeneratedMenu>();
                if(layout.generatedMenu==null) throw new Exception("No se encontró HashiGeneratedMenu en " + path);
                layout.generatedHeading=Required(canvas.transform,"Encabezado");
                layout.confirmationQuestion=Required(canvas.transform,"Confirmacion reinicio/Pregunta");
            }
        }
        if(!main){
            bool cameraExists=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Camera>(true)).Any(c=>c.enabled && c.gameObject.activeInHierarchy);
            if(!cameraExists){
                var go=new GameObject("Camara fondo selector",typeof(Camera));
                var camera=go.GetComponent<Camera>(); camera.clearFlags=CameraClearFlags.SolidColor;
                camera.backgroundColor=new Color32(15,79,102,255); camera.cullingMask=0; camera.depth=-100;
                Debug.Log("Hashi: cámara de fondo añadida al selector para evitar el aviso sin cámara.");
            }
        }
        EditorSceneManager.MarkSceneDirty(scene);
        if(!EditorSceneManager.SaveScene(scene)) throw new Exception("No se pudo guardar " + path);
        Debug.Log("Hashi: adaptada " + path);
    }
    private static RectTransform Required(Transform parent,string path)
    {
        var found=parent.Find(path) as RectTransform;
        if(found==null) throw new Exception("No se encontró " + path + " dentro de " + parent.name);
        return found;
    }
}
#endif
