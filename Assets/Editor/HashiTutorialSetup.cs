#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public static class HashiTutorialSetup
{
    [MenuItem("Tools/Hashi/Instalar tutorial breve")]
    public static void Install(){
        if(!EditorUtility.DisplayDialog("Hashi","Se añadirá el tutorial por pantallas a la escena Tutorial actual. Los textos antiguos se ocultarán, sin borrar objetos ni reemplazar prefabs. Haz antes una copia del proyecto.","Continuar","Cancelar"))return;
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        string previous=SceneManager.GetActiveScene().path;
        try{
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/Tutorial.unity",OpenSceneMode.Single);
            Canvas canvas=null;foreach(var root in scene.GetRootGameObjects())if(root.name=="Canvas")canvas=root.GetComponent<Canvas>();
            if(canvas==null)throw new Exception("Falta Canvas en Tutorial.");
            var existing=canvas.GetComponent<HashiTutorial>();
            if(existing!=null){
                if(existing.safePanel==null || existing.pages==null || existing.pages.Length==0)throw new Exception("El tutorial existente tiene referencias incompletas.");
                Debug.Log("Hashi: tutorial existente conservado.");
            }else{
                if(canvas.transform.Find("Tutorial breve")!=null)throw new Exception("Ya existe un objeto Tutorial breve sin configurar.");
                var original=canvas.transform.Find("Rule");var oldText=original!=null?original.GetComponent<Text>():null;
                Font font=oldText!=null && oldText.font!=null?oldText.font:Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                if(font==null)throw new Exception("No se encontró una fuente para el tutorial.");
                Hide(canvas.transform,"Rule");Hide(canvas.transform,"Operation");Hide(canvas.transform,"TopUI");
                Build(canvas,font);
                var bank=AssetDatabase.LoadAssetAtPath<HashiSfxSettings>("Assets/HashiConfiguracion/Efectos.asset");
                if(bank!=null){var sfx=canvas.GetComponent<HashiSfxScene>();if(sfx==null)sfx=canvas.gameObject.AddComponent<HashiSfxScene>();if(sfx.settings==null)sfx.settings=bank;}
                EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new Exception("No se pudo guardar la escena Tutorial.");
                Debug.Log("Hashi: tutorial breve de cuatro pantallas instalado; textos antiguos conservados y ocultos.");
            }
            if(!string.IsNullOrEmpty(previous)&&File.Exists(previous))EditorSceneManager.OpenScene(previous,OpenSceneMode.Single);
            EditorUtility.DisplayDialog("Hashi","Tutorial instalado. Edita sus páginas en la escena Tutorial > Canvas > HashiTutorial y prueba ambas orientaciones.","Aceptar");
        }catch(Exception e){Debug.LogException(e);EditorUtility.DisplayDialog("Hashi","Instalación incompleta. Revisa la consola y restaura tu copia si fuera necesario.\n"+e.Message,"Aceptar");}
    }
    private static void Hide(Transform parent,string name){var t=parent.Find(name);if(t!=null){t.gameObject.SetActive(false);PrefabUtility.RecordPrefabInstancePropertyModifications(t.gameObject);}}
    private static void Build(Canvas canvas,Font font){
        var root=Box(canvas.transform,"Tutorial breve",new Color32(20,110,140,255));
        var safe=(RectTransform)root.transform;safe.anchorMin=Vector2.zero;safe.anchorMax=Vector2.one;safe.offsetMin=Vector2.zero;safe.offsetMax=Vector2.zero;
        var title=TextBox(safe,"Titulo",font,55,TextAnchor.MiddleCenter,new Vector2(.06f,.79f),new Vector2(.94f,.92f));
        var body=TextBox(safe,"Contenido",font,46,TextAnchor.UpperLeft,new Vector2(.09f,.24f),new Vector2(.91f,.76f));
        var counter=TextBox(safe,"Pagina",font,30,TextAnchor.MiddleCenter,new Vector2(.38f,.14f),new Vector2(.62f,.21f));
        Text previousLabel,nextLabel,exitLabel;
        var previous=MakeButton(safe,"Anterior","Anterior",font,new Vector2(.05f,.035f),new Vector2(.34f,.12f),out previousLabel);
        var exit=MakeButton(safe,"Salir","Salir",font,new Vector2(.37f,.035f),new Vector2(.63f,.12f),out exitLabel);
        var next=MakeButton(safe,"Siguiente","Siguiente",font,new Vector2(.66f,.035f),new Vector2(.95f,.12f),out nextLabel);
        var ui=canvas.gameObject.AddComponent<HashiTutorial>();ui.safePanel=safe;ui.titleText=title;ui.bodyText=body;ui.pageText=counter;ui.previousButton=previous;ui.nextButton=next;ui.exitButton=exit;ui.nextLabel=nextLabel;
        ui.pages=new[]{
            new HashiTutorialPage("El objetivo","Une todas las islas en una sola red.\n\nEl número de cada isla indica cuántos puentes deben llegar a ella."),
            new HashiTutorialPage("Los puentes","Une islas vecinas en horizontal o vertical.\n\nEntre dos islas puede haber uno o dos puentes. Los puentes no pueden cruzarse ni pasar por otra isla."),
            new HashiTutorialPage("Cómo jugar","Desliza desde una isla hacia otra para crear un puente.\n\nRepite el gesto o toca el puente: añadirás una segunda línea si es posible o lo quitarás."),
            new HashiTutorialPage("Pistas y racha","La marca verde indica que la isla tiene el número de puentes pedido; no garantiza que sean correctos. Puedes ocultarla.\n\nLa bombilla marca un error en rojo o añade un puente.\n\nLa racha cuenta puzles resueltos seguidos. Al rendirte guardas el puzle, pero la racha vuelve a cero.")
        };
    }
    private static GameObject Box(Transform parent,string name,Color color){
        var go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));go.layer=parent.gameObject.layer;
        ((RectTransform)go.transform).SetParent(parent,false);go.GetComponent<Image>().color=color;return go;
    }
    private static void Anchors(RectTransform rect,Vector2 min,Vector2 max){rect.anchorMin=min;rect.anchorMax=max;rect.offsetMin=Vector2.zero;rect.offsetMax=Vector2.zero;}
    private static Text TextBox(Transform parent,string name,Font font,int maxSize,TextAnchor alignment,Vector2 min,Vector2 max){
        var go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Text));go.layer=parent.gameObject.layer;
        var r=(RectTransform)go.transform;r.SetParent(parent,false);Anchors(r,min,max);
        var text=go.GetComponent<Text>();text.font=font;text.color=Color.white;text.alignment=alignment;text.fontSize=maxSize;text.resizeTextForBestFit=true;text.resizeTextMinSize=20;text.resizeTextMaxSize=maxSize;text.raycastTarget=false;return text;
    }
    private static Button MakeButton(Transform parent,string name,string label,Font font,Vector2 min,Vector2 max,out Text text){
        var go=Box(parent,name,new Color32(237,242,243,255));var rect=(RectTransform)go.transform;Anchors(rect,min,max);
        var button=go.AddComponent<Button>();button.targetGraphic=go.GetComponent<Image>();
        text=TextBox(go.transform,"Texto",font,35,TextAnchor.MiddleCenter,new Vector2(.04f,.05f),new Vector2(.96f,.95f));text.color=new Color32(15,75,95,255);text.text=label;return button;
    }
}
#endif
