#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class HashiGeneratedSetup
{
    private const string ScenePath="Assets/Scenes/GeneratedSelect.unity";
    private static Font font;
    [MenuItem("Tools/Hashi/Instalar menu automatico")]
    public static void Install()
    {
        if(File.Exists(ScenePath)) {
            EditorUtility.DisplayDialog("Hashi", "La escena GeneratedSelect ya existe. No se ha sobrescrito.", "Aceptar"); return;
        }
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        // Unity 2023+ utiliza LegacyRuntime; versiones anteriores pueden usar Arial.
        try { font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); }
        catch (System.ArgumentException) { font=Resources.GetBuiltinResource<Font>("Arial.ttf"); }
        var eventSystem=new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
        var canvasObject=new GameObject("Canvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        var canvas=canvasObject.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        var scaler=canvasObject.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1920,1080); scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.MatchWidthOrHeight; scaler.matchWidthOrHeight=0.5f;
        var root=canvasObject.GetComponent<RectTransform>();
        var background=Panel(root,"Fondo",ColorFrom(15,79,102,255),Vector2.zero,new Vector2(1920,1080));
        background.anchorMin=Vector2.zero; background.anchorMax=Vector2.one; background.sizeDelta=Vector2.zero;
        var controller=canvasObject.AddComponent<HashiGeneratedMenu>();
        Label(root,"Encabezado","HASHI · PARTIDAS AUTOMÁTICAS",new Vector2(0,370),new Vector2(1600,80),52);
        controller.titleText=Label(root,"Dificultad seleccionada","",new Vector2(0,260),new Vector2(1600,70),42);
        controller.difficultyButtons=new Button[4];
        for(int i=0;i<4;i++)
            controller.difficultyButtons[i]=Button(root,"Dificultad "+i,HashiLevelGenerator.DifficultyNames[i],new Vector2(-510+i*340,145),new Vector2(300,90),31);
        controller.infoText=Label(root,"Progreso","",new Vector2(0,35),new Vector2(1600,65),32);
        controller.continueButton=Button(root,"Continuar","Continuar",new Vector2(-240,-100),new Vector2(420,105),36);
        controller.continueText=controller.continueButton.GetComponentInChildren<Text>();
        controller.newButton=Button(root,"Nueva partida","Empezar de nuevo",new Vector2(240,-100),new Vector2(420,105),32);
        controller.messageText=Label(root,"Mensaje","",new Vector2(0,-205),new Vector2(1500,80),28);
        controller.backButton=Button(root,"Volver","Volver",new Vector2(-240,-340),new Vector2(420,90),32);
        controller.legacyButton=Button(root,"Niveles originales","Niveles originales",new Vector2(240,-340),new Vector2(420,90),29);
        var confirm=Panel(root,"Confirmacion reinicio",new Color(0,0,0,.85f),Vector2.zero,new Vector2(1920,1080));
        confirm.anchorMin=Vector2.zero; confirm.anchorMax=Vector2.one; confirm.sizeDelta=Vector2.zero;
        Label(confirm,"Pregunta","¿Empezar de nuevo esta dificultad?\nSe reemplazará su progreso.",new Vector2(0,100),new Vector2(1400,160),38);
        controller.confirmButton=Button(confirm,"Confirmar","Sí, empezar de nuevo",new Vector2(-250,-90),new Vector2(460,100),30);
        controller.cancelButton=Button(confirm,"Cancelar","Cancelar",new Vector2(250,-90),new Vector2(460,100),32);
        controller.confirmationPanel=confirm.gameObject; confirm.gameObject.SetActive(false);
        if(!EditorSceneManager.SaveScene(scene,ScenePath)) { EditorUtility.DisplayDialog("Hashi","No se guardó la escena.","Aceptar"); return; }
        var scenes=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        if(!scenes.Exists(s => s.path==ScenePath)) scenes.Add(new EditorBuildSettingsScene(ScenePath,true));
        EditorBuildSettings.scenes=scenes.ToArray(); AssetDatabase.SaveAssets();
        if(File.Exists("Assets/Scenes/MainMenu.unity")) EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        EditorUtility.DisplayDialog("Hashi", "Menú creado y añadido a Build Settings. Prueba desde MainMenu en modo Play.", "Aceptar");
    }
    private static RectTransform Panel(Transform parent,string name,Color color,Vector2 pos,Vector2 size)
    {
        var go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));
        var rect=go.GetComponent<RectTransform>(); rect.SetParent(parent,false); rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f);
        rect.sizeDelta=size; rect.anchoredPosition=pos; go.GetComponent<Image>().color=color; return rect;
    }
    private static Text Label(Transform parent,string name,string content,Vector2 pos,Vector2 size,int fontSize)
    {
        var go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Text));
        var rect=go.GetComponent<RectTransform>(); rect.SetParent(parent,false); rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f);
        rect.sizeDelta=size; rect.anchoredPosition=pos;
        var text=go.GetComponent<Text>(); text.font=font; text.text=content; text.fontSize=fontSize; text.alignment=TextAnchor.MiddleCenter;
        text.color=Color.white; text.raycastTarget=false; text.resizeTextForBestFit=true; text.resizeTextMinSize=18; text.resizeTextMaxSize=fontSize;
        return text;
    }
    private static Button Button(Transform parent,string name,string caption,Vector2 pos,Vector2 size,int fontSize)
    {
        var rect=Panel(parent,name,ColorFrom(239,243,243,255),pos,size);
        var button=rect.gameObject.AddComponent<Button>(); button.targetGraphic=rect.GetComponent<Image>();
        var label=Label(rect,"Texto",caption,Vector2.zero,size-Vector2.one*16,fontSize); label.color=ColorFrom(18,70,87,255);
        return button;
    }
    private static Color ColorFrom(byte r,byte g,byte b,byte a) { return new Color32(r,g,b,a); }
}
#endif
