#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Lean.Gui;

public static class HashiVictorySetup
{
    [MenuItem("Tools/Hashi/Instalar racha y celebracion")]
    public static void Install(){
        if(!EditorUtility.DisplayDialog("Hashi","Se añadirá la racha, un botón Salir y confeti UI a la escena Game actual, sin reemplazar prefabs. Haz antes una copia del proyecto.","Continuar","Cancelar"))return;
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        string previous=SceneManager.GetActiveScene().path;
        try{
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/Game.unity",OpenSceneMode.Single);
            Canvas canvas=null;GameMain game=null;
            foreach(var root in scene.GetRootGameObjects()){
                if(root.name=="Canvas")canvas=root.GetComponent<Canvas>();
                var g=root.GetComponentInChildren<GameMain>(true);if(g!=null)game=g;
            }
            if(canvas==null||game==null)throw new Exception("Faltan Canvas o GameMain en Game.");
            var existing=canvas.GetComponent<HashiVictoryUI>();
            if(existing!=null){
                if(existing.streakText==null||existing.confettiLayer==null||existing.victoryButtons==null||existing.nextButton==null||existing.exitButton==null)throw new Exception("La celebración existente tiene referencias incompletas.");
                Debug.Log("Hashi: celebración ya instalada; se conserva su configuración.");
            }else{
                var so=new SerializedObject(game);
                var next=so.FindProperty("nextButton").objectReferenceValue as LeanButton;
                var buttons=so.FindProperty("levelButtons").objectReferenceValue as GameObject;
                var milestone=so.FindProperty("milestoneDifficultyButton").objectReferenceValue as LeanButton;
                var status=so.FindProperty("statusText").objectReferenceValue as Text;
                if(next==null||buttons==null||status==null||status.font==null) throw new Exception("Faltan referencias de GameMain.");
                if(canvas.transform.Find("Texto Racha")!=null||canvas.transform.Find("Confeti UI")!=null||buttons.transform.Find("Salir despues de victoria")!=null)throw new Exception("Existen objetos sin componente de celebración: revísalos antes de instalar.");
                var guids=AssetDatabase.FindAssets("t:Sprite",new[]{"Assets/Images/Confeti"});
                Array.Sort(guids,StringComparer.Ordinal);
                var sprites=new List<Sprite>(); foreach(var id in guids){var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GUIDToAssetPath(id));if(sprite!=null)sprites.Add(sprite);}
                if(sprites.Count==0) throw new Exception("No hay sprites en Assets/Images/Confeti. Comprueba la importación como Sprite (2D and UI).");
                var textGo=new GameObject("Texto Racha",typeof(RectTransform),typeof(CanvasRenderer),typeof(Text));
                var r=(RectTransform)textGo.transform;r.SetParent(canvas.transform,false);r.anchorMin=r.anchorMax=new Vector2(.5f,1f);r.sizeDelta=new Vector2(600,40);
                var text=textGo.GetComponent<Text>(); text.font=status.font;text.fontSize=32;text.color=Color.white;text.alignment=TextAnchor.MiddleCenter;text.raycastTarget=false;text.resizeTextForBestFit=true;text.resizeTextMinSize=16;text.resizeTextMaxSize=32;text.text="Racha: 0";
                var layerGo=new GameObject("Confeti UI",typeof(RectTransform));var layer=(RectTransform)layerGo.transform;layer.SetParent(canvas.transform,false);layer.anchorMin=Vector2.zero;layer.anchorMax=Vector2.one;layer.offsetMin=Vector2.zero;layer.offsetMax=Vector2.zero;
                var clone=UnityEngine.Object.Instantiate(next.gameObject,buttons.transform);clone.name="Salir despues de victoria";
                var exit=clone.GetComponent<LeanButton>();if(exit==null)throw new Exception("El botón Siguiente no contiene LeanButton.");
                for(int i=exit.OnClick.GetPersistentEventCount()-1;i>=0;i--)UnityEventTools.RemovePersistentListener(exit.OnClick,i);
                var caption=clone.GetComponentInChildren<Text>(true);if(caption!=null){caption.text="Salir";caption.resizeTextForBestFit=true;}
                var component=canvas.gameObject.AddComponent<HashiVictoryUI>();component.streakText=text;component.confettiLayer=layer;component.victoryButtons=buttons.transform as RectTransform;component.nextButton=next;component.milestoneButton=milestone;component.exitButton=exit;component.sprites=sprites.ToArray();
                UnityEventTools.AddPersistentListener(exit.OnClick,component.ExitAfterVictory);
                EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new Exception("No se pudo guardar Game.");
                Debug.Log("Hashi: racha, salida y celebración instaladas con "+sprites.Count+" sprites.");
            }
            if(!string.IsNullOrEmpty(previous)&&System.IO.File.Exists(previous))EditorSceneManager.OpenScene(previous,OpenSceneMode.Single);
            EditorUtility.DisplayDialog("Hashi","Instalación terminada. Prueba una victoria, otra por pista, el giro y los botones en Android.","Aceptar");
        }catch(Exception e){Debug.LogException(e);EditorUtility.DisplayDialog("Hashi","Instalación incompleta. Revisa la consola y restaura tu copia si es necesario.\n"+e.Message,"Aceptar");}
    }
}
#endif
