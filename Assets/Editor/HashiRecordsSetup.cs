#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class HashiRecordsSetup
{
    [MenuItem("Tools/Hashi/Instalar records y rendicion")]
    public static void Install()
    {
        if(!EditorUtility.DisplayDialog("Hashi", "Se modificarán las escenas actuales MainMenu, GeneratedSelect y Game; se añadirán controles editables y se ocultarán los accesos al editor y a la galería, sin borrar sus archivos. Haz antes una copia del proyecto.", "Continuar", "Cancelar")) return;
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        string previous=SceneManager.GetActiveScene().path;
        try{
            SetupMain(); SetupSelector(); SetupGame();
            if(!string.IsNullOrEmpty(previous) && System.IO.File.Exists(previous)) EditorSceneManager.OpenScene(previous,OpenSceneMode.Single);
            EditorUtility.DisplayDialog("Hashi", "Controles instalados. Prueba en Play horizontal y vertical, y después en Android.", "Aceptar");
        }catch(Exception e){
            Debug.LogException(e);
            EditorUtility.DisplayDialog("Hashi", "Instalación incompleta. Revisa la consola. Algunas escenas pueden haberse guardado; restaura la copia si fuera necesario.\n"+e.Message,"Aceptar");
        }
    }
    private static Canvas OpenCanvas(string path,out Scene scene){
        scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
        foreach(var go in scene.GetRootGameObjects()) if(go.name=="Canvas" && go.GetComponent<Canvas>()!=null) return go.GetComponent<Canvas>();
        throw new Exception("Falta Canvas en "+path);
    }
    private static void Save(Scene scene){
        EditorSceneManager.MarkSceneDirty(scene);
        if(!EditorSceneManager.SaveScene(scene)) throw new Exception("No se pudo guardar "+scene.path);
    }
    private static Transform Need(Transform parent,string path){
        var t=parent.Find(path); if(t==null) throw new Exception("Falta "+parent.name+"/"+path); return t;
    }
    private static void SetupMain(){
        Scene scene; var canvas=OpenCanvas("Assets/Scenes/MainMenu.unity",out scene);
        var menu=Need(canvas.transform,"MainMenu");
        var editor=Need(menu,"Editor").gameObject; editor.SetActive(false);
        var gallery=Need(menu,"Gallery").gameObject; gallery.SetActive(false);
        PrefabUtility.RecordPrefabInstancePropertyModifications(editor);
        PrefabUtility.RecordPrefabInstancePropertyModifications(gallery);
        Save(scene); Debug.Log("Hashi: accesos antiguos ocultados en MainMenu; archivos conservados.");
    }
    private static void SetupSelector(){
        Scene scene; var canvas=OpenCanvas("Assets/Scenes/GeneratedSelect.unity",out scene);
        var menu=canvas.GetComponent<HashiGeneratedMenu>(); var responsive=canvas.GetComponent<HashiResponsiveMenus>();
        if(menu==null || responsive==null || menu.continueButton==null || menu.backButton==null || menu.legacyButton==null) throw new Exception("Faltan referencias del selector adaptable.");
        var existing=canvas.GetComponent<HashiRecordsPanel>();
        if(existing!=null){
            if(existing.openButton==null || existing.closeButton==null || existing.panel==null || existing.recordsText==null) throw new Exception("El panel de récords existente tiene referencias incompletas.");
            Debug.Log("Hashi: panel de récords existente conservado.");
        }else{
            if(canvas.transform.Find("Boton Records")!=null || canvas.transform.Find("Panel Records")!=null) throw new Exception("Existen objetos de récords sin componente: revísalos antes de instalar.");
            var buttonGo=UnityEngine.Object.Instantiate(menu.continueButton.gameObject,canvas.transform);
            buttonGo.name="Boton Records";
            var open=buttonGo.GetComponent<Button>(); open.onClick=new Button.ButtonClickedEvent(); open.interactable=true;
            var rect=buttonGo.transform as RectTransform; rect.anchoredPosition=new Vector2(0,-340); rect.sizeDelta=new Vector2(420,90);
            var caption=buttonGo.GetComponentInChildren<Text>(true); caption.text="Récords"; caption.resizeTextForBestFit=true;
            (menu.backButton.transform as RectTransform).anchoredPosition=new Vector2(-480,-340);
            (menu.legacyButton.transform as RectTransform).anchoredPosition=new Vector2(480,-340);
            responsive.recordsButton=open;
            if(responsive.backLayout==null) responsive.backLayout=new HashiResponsiveMenus.PortraitElement(-260,-555,1.1f);
            else {responsive.backLayout.position=new Vector2(-260,-555);responsive.backLayout.scale=1.1f;}
            if(responsive.recordsLayout==null) responsive.recordsLayout=new HashiResponsiveMenus.PortraitElement(260,-555,1.1f);
            Font font=caption.font;
            Text body; Button confirm,unused; GameObject overlay=CreateModal(canvas.transform,"Panel Records","RÉCORDS","",font,false,out body,out confirm,out unused);
            var view=canvas.gameObject.AddComponent<HashiRecordsPanel>();
            view.openButton=open;view.closeButton=confirm;view.panel=overlay;view.recordsText=body;
            var closeText=confirm.GetComponentInChildren<Text>(true);closeText.text="Cerrar";
        }
        Save(scene);Debug.Log("Hashi: panel de récords instalado en GeneratedSelect.");
    }
    private static void SetupGame(){
        Scene scene;var canvas=OpenCanvas("Assets/Scenes/Game.unity",out scene);
        GameMain game=null;
        foreach(var root in scene.GetRootGameObjects()){game=root.GetComponentInChildren<GameMain>(true);if(game!=null) break;}
        if(game==null) throw new Exception("Falta GameMain en Game.");
        var previous=canvas.GetComponent<HashiSurrenderUI>();
        if(previous!=null){
            if(previous.game==null || previous.openButton==null || previous.confirmButton==null || previous.cancelButton==null || previous.panel==null || previous.message==null) throw new Exception("El panel de rendición existente tiene referencias incompletas.");
            Debug.Log("Hashi: rendición existente conservada.");
        }else{
            var top=Need(canvas.transform,"Top/RightButtons");
            if(top.Find("Boton Rendirse")!=null || canvas.transform.Find("Panel Rendicion")!=null) throw new Exception("Existen objetos de rendición sin componente: revísalos antes de instalar.");
            var labelFont=canvas.GetComponentInChildren<Text>(true);
            if(labelFont==null || labelFont.font==null) throw new Exception("No se encontró una fuente para la interfaz.");
            var open=MakeButton(top,"Boton Rendirse","Rendir",labelFont.font,new Vector2(0,0),new Vector2(140,80),27);
            Text body; Button confirm,cancel;
            var overlay=CreateModal(canvas.transform,"Panel Rendicion","RENDIRSE","",labelFont.font,true,out body,out confirm,out cancel);
            confirm.GetComponentInChildren<Text>(true).text="Guardar y salir";
            cancel.GetComponentInChildren<Text>(true).text="Cancelar";
            var ui=canvas.gameObject.AddComponent<HashiSurrenderUI>();
            ui.game=game;ui.openButton=open;ui.confirmButton=confirm;ui.cancelButton=cancel;ui.panel=overlay;ui.message=body;
        }
        var oldGallery=canvas.transform.Find("GamePanelParent/LevelButtons/Gallery");
        if(oldGallery!=null){oldGallery.gameObject.SetActive(false);PrefabUtility.RecordPrefabInstancePropertyModifications(oldGallery.gameObject);}
        Save(scene);Debug.Log("Hashi: rendición instalada en Game; el prefab Top no se ha sustituido.");
    }
    private static GameObject CreateModal(Transform parent,string name,string title,string content,Font font,bool twoButtons,out Text body,out Button primary,out Button secondary){
        var overlay=Box(parent,name,new Color(0,0,0,.82f),Vector2.zero,Vector2.zero);
        var rootRect=overlay.transform as RectTransform;rootRect.anchorMin=Vector2.zero;rootRect.anchorMax=Vector2.one;rootRect.offsetMin=Vector2.zero;rootRect.offsetMax=Vector2.zero;
        var card=Box(overlay.transform,"Contenido",new Color32(15,79,102,255),Vector2.zero,new Vector2(950,620));
        var fit=overlay.AddComponent<HashiModalFit>();fit.content=card.transform as RectTransform;
        MakeText(card.transform,"Titulo",title,font,new Vector2(0,230),new Vector2(850,80),48);
        body=MakeText(card.transform,"Texto",content,font,new Vector2(0,40),new Vector2(850,280),36);
        body.resizeTextForBestFit=true;body.resizeTextMinSize=18;body.resizeTextMaxSize=36;
        if(twoButtons){
            primary=MakeButton(card.transform,"Confirmar","Confirmar",font,new Vector2(-225,-220),new Vector2(410,90),30);
            secondary=MakeButton(card.transform,"Cancelar","Cancelar",font,new Vector2(225,-220),new Vector2(410,90),30);
        }else{
            primary=MakeButton(card.transform,"Cerrar","Cerrar",font,new Vector2(0,-220),new Vector2(410,90),30);secondary=null;
        }
        overlay.SetActive(false);return overlay;
    }
    private static GameObject Box(Transform parent,string name,Color color,Vector2 pos,Vector2 size){
        var go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));
        var r=go.GetComponent<RectTransform>();r.SetParent(parent,false);r.anchorMin=r.anchorMax=new Vector2(.5f,.5f);r.anchoredPosition=pos;r.sizeDelta=size;
        go.GetComponent<Image>().color=color;return go;
    }
    private static Text MakeText(Transform parent,string name,string text,Font font,Vector2 pos,Vector2 size,int fontSize){
        var go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Text));var r=go.GetComponent<RectTransform>();
        r.SetParent(parent,false);r.anchorMin=r.anchorMax=new Vector2(.5f,.5f);r.anchoredPosition=pos;r.sizeDelta=size;
        var label=go.GetComponent<Text>();label.text=text;label.font=font;label.fontSize=fontSize;label.color=Color.white;label.alignment=TextAnchor.MiddleCenter;label.raycastTarget=false;return label;
    }
    private static Button MakeButton(Transform parent,string name,string text,Font font,Vector2 pos,Vector2 size,int fontSize){
        var go=Box(parent,name,new Color32(239,243,243,255),pos,size);var button=go.AddComponent<Button>(); button.targetGraphic=go.GetComponent<Image>();
        var label=MakeText(go.transform,"Texto",text,font,Vector2.zero,size-Vector2.one*12,fontSize);label.color=new Color32(18,70,87,255);label.resizeTextForBestFit=true;label.resizeTextMinSize=12;label.resizeTextMaxSize=fontSize;
        return button;
    }
}
#endif
