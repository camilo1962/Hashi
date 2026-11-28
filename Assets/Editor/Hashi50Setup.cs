#if UNITY_EDITOR
using System;
using Lean.Gui;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Hashi50Setup
{
    [MenuItem("Tools/Hashi/Instalar opcion tras nivel 50")]
    public static void Install()
    {
        if(!EditorUtility.DisplayDialog("Hashi","Se añadirá un botón editable a la escena Game existente. No se reemplazarán escenas ni prefabs. Haz primero una copia del proyecto.","Continuar","Cancelar")) return;
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        string previous=SceneManager.GetActiveScene().path;
        try{
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/Game.unity",OpenSceneMode.Single);
            GameMain game=null;
            foreach(var root in scene.GetRootGameObjects()){
                var component=root.GetComponentInChildren<GameMain>(true);
                if(component!=null){game=component;break;}
            }
            if(game==null) throw new Exception("No se encontró GameMain en la escena Game.");
            var serialized=new SerializedObject(game);
            var next=serialized.FindProperty("nextButton").objectReferenceValue as LeanButton;
            var buttons=serialized.FindProperty("levelButtons").objectReferenceValue as GameObject;
            var target=serialized.FindProperty("milestoneDifficultyButton");
            if(target==null || next==null || buttons==null) throw new Exception("Faltan referencias de GameMain.");
            if(target.objectReferenceValue!=null){
                Debug.Log("Hashi: el botón ya está asignado; no se ha duplicado.");
            }else{
                var existing=buttons.transform.Find("Cambiar dificultad (nivel 50)");
                if(existing!=null) throw new Exception("Ya existe un objeto con ese nombre sin asignar; revísalo antes de repetir la instalación.");
                var clone=UnityEngine.Object.Instantiate(next.gameObject,buttons.transform);
                clone.name="Cambiar dificultad (nivel 50)";
                var button=clone.GetComponent<LeanButton>();
                if(button==null) throw new Exception("El botón duplicado no tiene LeanButton.");
                for(int i=button.OnClick.GetPersistentEventCount()-1;i>=0;i--) UnityEventTools.RemovePersistentListener(button.OnClick,i);
                UnityEventTools.AddPersistentListener(button.OnClick,game.ChooseGeneratedDifficulty);
                var rect=clone.transform as RectTransform;
                if(rect!=null) rect.sizeDelta=new Vector2(350f,rect.sizeDelta.y);
                var text=clone.GetComponentInChildren<Text>(true);
                if(text!=null){ text.text="Cambiar dificultad"; text.resizeTextForBestFit=true; text.resizeTextMinSize=12; text.resizeTextMaxSize=28; }
                clone.SetActive(false);
                target.objectReferenceValue=button;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                EditorSceneManager.MarkSceneDirty(scene);
                if(!EditorSceneManager.SaveScene(scene)) throw new Exception("No se pudo guardar Game.unity.");
                Debug.Log("Hashi: opción de cambio de dificultad instalada en Game.");
            }
            if(!string.IsNullOrEmpty(previous) && System.IO.File.Exists(previous)) EditorSceneManager.OpenScene(previous,OpenSceneMode.Single);
            EditorUtility.DisplayDialog("Hashi","Opción instalada. Sus valores y sprite se pueden editar en Game > Canvas > GamePanelParent > LevelButtons.","Aceptar");
        }catch(Exception e){ Debug.LogException(e); EditorUtility.DisplayDialog("Hashi","Instalación incompleta. Revisa la consola; restaura tu copia si es necesario.\n"+e.Message,"Aceptar"); }
    }
}
#endif
