#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class HashiHintsSetup
{
    private const string GameScene = "Assets/Scenes/Game.unity";
    [MenuItem("Tools/Hashi/Mostrar carpeta de guardados")]
    public static void ShowSaves()
    {
        var path=Path.Combine(Application.persistentDataPath,"HashiGenerated");
        if(!Directory.Exists(path)){ EditorUtility.DisplayDialog("Hashi", "Aún no existe la carpeta de partidas generadas.\n"+path, "Aceptar"); return; }
        EditorUtility.RevealInFinder(path);
    }

    [MenuItem("Tools/Hashi/Instalar boton de pistas")]
    public static void Install()
    {
        if(!File.Exists(GameScene)){ EditorUtility.DisplayDialog("Hashi", "No se encuentra " + GameScene, "Aceptar"); return; }
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene=EditorSceneManager.OpenScene(GameScene,OpenSceneMode.Single);
        var game=Object.FindObjectOfType<GameMain>();
        if(game==null){ EditorUtility.DisplayDialog("Hashi", "No se encontró GameMain en la escena Game.", "Aceptar"); return; }
        var canvas=game.GetComponentInParent<Canvas>();
        if(canvas==null){ EditorUtility.DisplayDialog("Hashi", "No se encontró el Canvas del tablero.", "Aceptar"); return; }
        if(game.hintButton!=null){ EditorUtility.DisplayDialog("Hashi", "El botón de pistas ya está instalado; no se ha duplicado.", "Aceptar"); return; }
        Font font;
        try { font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); }
        catch(System.ArgumentException) { font=Resources.GetBuiltinResource<Font>("Arial.ttf"); }
        var buttonObject=new GameObject("Botón pistas",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image),typeof(Button));
        var rect=buttonObject.GetComponent<RectTransform>(); rect.SetParent(canvas.transform,false);
        rect.anchorMin=rect.anchorMax=new Vector2(1,0); rect.pivot=new Vector2(1,0);
        rect.anchoredPosition=new Vector2(-40,25); rect.sizeDelta=new Vector2(260,75);
        buttonObject.GetComponent<Image>().color=new Color32(240,244,244,255);
        var button=buttonObject.GetComponent<Button>();
        var label=CreateText(rect,"Texto pistas",font);
        var textRect=label.rectTransform; textRect.anchorMin=Vector2.zero; textRect.anchorMax=Vector2.one;
        textRect.offsetMin=Vector2.zero; textRect.offsetMax=Vector2.zero;
        label.text="Pistas"; label.fontSize=30; label.color=new Color32(18,70,87,255);
        UnityEventTools.AddPersistentListener(button.onClick,game.UseHint);
        var message=CreateText(canvas.transform,"Mensaje pistas",font);
        var messageRect=message.rectTransform; messageRect.anchorMin=messageRect.anchorMax=new Vector2(0,0);
        messageRect.pivot=new Vector2(0,0); messageRect.anchoredPosition=new Vector2(40,25); messageRect.sizeDelta=new Vector2(1450,75);
        message.alignment=TextAnchor.MiddleLeft; message.fontSize=28; message.color=Color.white; message.text="";
        game.hintButton=button; game.hintButtonText=label; game.hintMessage=message;
        PrefabUtility.RecordPrefabInstancePropertyModifications(game);
        EditorUtility.SetDirty(game); EditorSceneManager.MarkSceneDirty(scene);
        if(!EditorSceneManager.SaveScene(scene)){ EditorUtility.DisplayDialog("Hashi", "No se pudo guardar la escena Game. No cierres Unity sin revisarla.", "Aceptar"); return; }
        EditorUtility.DisplayDialog("Hashi", "Botón añadido a la escena Game. Abre MainMenu y prueba en Play.", "Aceptar");
    }
    private static Text CreateText(Transform parent,string name,Font font)
    {
        var go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Text));
        var rect=go.GetComponent<RectTransform>(); rect.SetParent(parent,false);
        var text=go.GetComponent<Text>(); text.font=font; text.alignment=TextAnchor.MiddleCenter;
        text.raycastTarget=false; text.resizeTextForBestFit=true; text.resizeTextMinSize=14; text.resizeTextMaxSize=30;
        return text;
    }
}
#endif
