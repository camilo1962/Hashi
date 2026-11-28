#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Lean.Gui;

public static class HashiAppearanceSetup
{
    private const string Folder="Assets/Images/NodosHashi";
    private const string AssetPath="Assets/Resources/HashiAppearanceSettings.asset";
    [MenuItem("Tools/Hashi/Instalar personalizacion de tablero")]
    public static void Install(){
        if(!EditorUtility.DisplayDialog("Hashi","Se importarán los sprites nuevos y se añadirá un acceso y un panel editable en MainMenu. No se sustituirán escenas ni prefabs. Haz antes una copia del proyecto.","Continuar","Cancelar"))return;
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        var old=SceneManager.GetActiveScene().path;
        try{
            var cfg=CreateSettings();
            var original=AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GUIDToAssetPath("a61ad81115bbc78438e554a7299d18ee"));
            if(original==null)throw new Exception("No se ha encontrado el sprite de nodo original.");
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity",OpenSceneMode.Single);
            Canvas canvas=null;foreach(var g in scene.GetRootGameObjects())if(g.name=="Canvas")canvas=g.GetComponent<Canvas>();
            if(canvas==null)throw new Exception("Falta Canvas en MainMenu.");
            var existing=canvas.GetComponent<HashiAppearancePanel>();
            if(existing!=null){
                if(existing.openButton==null || existing.panel==null || existing.closeButton==null || existing.optionTemplate==null)throw new Exception("El panel existente tiene referencias incompletas.");
                Debug.Log("Hashi: panel de personalización existente conservado.");
            }else{
                var menu=canvas.transform.Find("MainMenu");var play=menu!=null?menu.Find("Play"):null;
                if(menu==null || play==null || play.GetComponent<LeanButton>()==null)throw new Exception("No se encontró el botón Play del menú principal.");
                if(menu.Find("Personalizar")!=null || canvas.transform.Find("Panel Personalizacion")!=null)throw new Exception("Ya hay objetos de personalización sin configurar en la escena.");
                var referenceText=play.GetComponentInChildren<Text>(true);if(referenceText==null || referenceText.font==null)throw new Exception("No se encontró la fuente del menú.");
                var clone=UnityEngine.Object.Instantiate(play.gameObject,menu);clone.name="Personalizar";
                var button=clone.GetComponent<LeanButton>();
                for(int i=button.OnClick.GetPersistentEventCount()-1;i>=0;i--)UnityEventTools.RemovePersistentListener(button.OnClick,i);
                var exit=menu.Find("Exit");if(exit!=null)clone.transform.SetSiblingIndex(exit.GetSiblingIndex());
                var caption=clone.GetComponentInChildren<Text>(true);caption.text="PERSONALIZAR";caption.resizeTextForBestFit=true;caption.resizeTextMinSize=10;caption.resizeTextMaxSize=30;
                var controller=canvas.gameObject.AddComponent<HashiAppearancePanel>();
                BuildPanel(canvas.transform,controller,button,referenceText.font,original);
                UnityEventTools.AddPersistentListener(button.OnClick,controller.Open);
                // El listener persistente abre el panel. Evita registrarlo otra vez en Awake.
                EditorSceneManager.MarkSceneDirty(scene);
                if(!EditorSceneManager.SaveScene(scene))throw new Exception("No se pudo guardar MainMenu.");
                Debug.Log("Hashi: panel instalado con "+(cfg.nodeSprites==null?0:cfg.nodeSprites.Length)+" sprites de nodo.");
            }
            if(!string.IsNullOrEmpty(old)&&File.Exists(old))EditorSceneManager.OpenScene(old,OpenSceneMode.Single);
            EditorUtility.DisplayDialog("Hashi","Panel instalado. Edita el array Node Sprites en Assets/Resources/HashiAppearanceSettings. Comprueba la apariencia y las interacciones en Play y Android.","Aceptar");
        }catch(Exception e){Debug.LogException(e);EditorUtility.DisplayDialog("Hashi","Instalación incompleta. Revisa la consola. Si fuera necesario, restaura tu copia.\n"+e.Message,"Aceptar");}
    }
    private static HashiAppearanceSettings CreateSettings(){
        var cfg=AssetDatabase.LoadAssetAtPath<HashiAppearanceSettings>(AssetPath);
        if(cfg!=null)return cfg;
        if(AssetDatabase.LoadMainAssetAtPath(AssetPath)!=null)throw new Exception("Ya existe otro recurso en "+AssetPath);
        if(!AssetDatabase.IsValidFolder(Folder))throw new Exception("Falta la carpeta "+Folder);
        var paths=Directory.GetFiles(Folder,"*.png");Array.Sort(paths,StringComparer.Ordinal);
        if(paths.Length==0)throw new Exception("No se encontraron sprites de nodo.");
        var sprites=new List<Sprite>();
        foreach(var nativePath in paths){
            string path=nativePath.Replace('\\','/');var importer=AssetImporter.GetAtPath(path) as TextureImporter;
            if(importer==null)throw new Exception("Falta el importador de "+path);
            if(importer.textureType!=TextureImporterType.Sprite || importer.spriteImportMode!=SpriteImportMode.Single){
                importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;importer.SaveAndReimport();
            }
            var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);if(sprite==null)throw new Exception("No se pudo importar "+path);sprites.Add(sprite);
        }
        if(!AssetDatabase.IsValidFolder("Assets/Resources"))AssetDatabase.CreateFolder("Assets","Resources");
        cfg=ScriptableObject.CreateInstance<HashiAppearanceSettings>();cfg.nodeSprites=sprites.ToArray();
        AssetDatabase.CreateAsset(cfg,AssetPath);AssetDatabase.SaveAssets();return cfg;
    }
    private static void BuildPanel(Transform canvas,HashiAppearancePanel controller,LeanButton open,Font font,Sprite original){
        var overlay=Box(canvas,"Panel Personalizacion",new Color(0,0,0,.82f),Vector2.zero,Vector2.zero);
        var full=(RectTransform)overlay.transform;full.anchorMin=Vector2.zero;full.anchorMax=Vector2.one;full.offsetMin=Vector2.zero;full.offsetMax=Vector2.zero;
        var card=Box(overlay.transform,"Contenido",new Color32(15,79,102,255),Vector2.zero,new Vector2(1100,1150));
        var fit=overlay.AddComponent<HashiModalFit>();fit.content=(RectTransform)card.transform;
        TextBlock(card.transform,"Titulo","PERSONALIZAR TABLERO",font,new Vector2(0,505),new Vector2(1000,70),44);
        TextBlock(card.transform,"Subtitulo Nodos","NODOS  ·  desliza para ver más",font,new Vector2(0,425),new Vector2(1000,50),30);
        var nodeContent=ScrollArea(card.transform,"Nodos",new Vector2(0,230),new Vector2(900,320),true);
        var grid=nodeContent.gameObject.AddComponent<GridLayoutGroup>();grid.cellSize=new Vector2(150,150);grid.spacing=new Vector2(15,12);grid.constraint=GridLayoutGroup.Constraint.FixedColumnCount;grid.constraintCount=5;grid.childAlignment=TextAnchor.UpperCenter;
        var fitNodes=nodeContent.gameObject.AddComponent<ContentSizeFitter>();fitNodes.verticalFit=ContentSizeFitter.FitMode.PreferredSize;
        TextBlock(card.transform,"Subtitulo Colores","COLOR DE PUENTES",font,new Vector2(0,25),new Vector2(1000,45),30);
        var colorContent=ScrollArea(card.transform,"Colores",new Vector2(0,-55),new Vector2(900,100),false);
        AddHorizontalLayout(colorContent);
        TextBlock(card.transform,"Subtitulo Grosor","GROSOR DE PUENTES",font,new Vector2(0,-150),new Vector2(1000,45),30);
        var widthContent=ScrollArea(card.transform,"Grosores",new Vector2(0,-230),new Vector2(900,100),false);
        AddHorizontalLayout(widthContent);
        var toggleGo=Box(card.transform,"Mostrar marca",new Color32(32,107,128,255),new Vector2(0,-350),new Vector2(720,75));
        var toggle=toggleGo.AddComponent<Toggle>();toggle.targetGraphic=toggleGo.GetComponent<Image>();
        var square=Box(toggleGo.transform,"Casilla",Color.white,new Vector2(-315,0),new Vector2(45,45));
        var fill=Box(square.transform,"Marca",new Color(.08f,.7f,.26f,1),Vector2.zero,new Vector2(30,30));
        toggle.graphic=fill.GetComponent<Image>();
        var toggleLabel=TextBlock(toggleGo.transform,"Texto","Mostrar marca verde de nodo completo",font,new Vector2(20,0),new Vector2(610,60),27);toggleLabel.raycastTarget=false;
        var close=MakeButton(card.transform,"Cerrar","Cerrar",font,new Vector2(0,-475),new Vector2(350,85));
        var templateGo=Box(card.transform,"Plantilla opcion",new Color(.08f,.25f,.32f,1),Vector2.zero,new Vector2(150,150));
        var choice=templateGo.AddComponent<HashiAppearanceOption>();choice.background=templateGo.GetComponent<Image>();choice.button=templateGo.AddComponent<Button>();choice.button.targetGraphic=choice.background;choice.button.transition=Selectable.Transition.None;
        var preview=Box(templateGo.transform,"Vista previa",Color.white,Vector2.zero,new Vector2(112,112));choice.preview=preview.GetComponent<Image>();choice.preview.raycastTarget=false;
        choice.label=TextBlock(templateGo.transform,"Texto", "5",font,Vector2.zero,new Vector2(130,100),55);choice.label.raycastTarget=false;
        var outline=choice.label.gameObject.AddComponent<Outline>();outline.effectColor=new Color(0,0,0,.85f);outline.effectDistance=new Vector2(1,-1);
        templateGo.SetActive(false);
        controller.openButton=open;controller.closeButton=close;controller.panel=overlay;controller.showMarkToggle=toggle;
        controller.nodeContent=nodeContent;controller.colorContent=colorContent;controller.widthContent=widthContent;controller.optionTemplate=choice;controller.originalNodeSprite=original;
        overlay.SetActive(false);
    }
    private static void AddHorizontalLayout(RectTransform content){
        var layout=content.gameObject.AddComponent<HorizontalLayoutGroup>();layout.childAlignment=TextAnchor.MiddleLeft;layout.spacing=15;layout.childControlWidth=false;layout.childControlHeight=false;layout.childForceExpandWidth=false;layout.childForceExpandHeight=false;
        var fit=content.gameObject.AddComponent<ContentSizeFitter>();fit.horizontalFit=ContentSizeFitter.FitMode.PreferredSize;
    }
    private static RectTransform ScrollArea(Transform parent,string name,Vector2 pos,Vector2 size,bool vertical){
        var area=Box(parent,name,new Color(.04f,.22f,.29f,.7f),pos,size);var viewport=(RectTransform)area.transform;
        area.AddComponent<RectMask2D>();var scroll=area.AddComponent<ScrollRect>();scroll.viewport=viewport;scroll.horizontal=!vertical;scroll.vertical=vertical;scroll.scrollSensitivity=45f;scroll.movementType=ScrollRect.MovementType.Clamped;
        var contentGo=new GameObject("Contenido",typeof(RectTransform));var content=(RectTransform)contentGo.transform;content.SetParent(viewport,false);
        if(vertical){content.anchorMin=new Vector2(0,1);content.anchorMax=new Vector2(1,1);content.pivot=new Vector2(.5f,1);content.anchoredPosition=Vector2.zero;content.sizeDelta=new Vector2(0,0);}
        else {content.anchorMin=content.anchorMax=new Vector2(0,.5f);content.pivot=new Vector2(0,.5f);content.anchoredPosition=Vector2.zero;content.sizeDelta=new Vector2(0,size.y);}
        scroll.content=content;return content;
    }
    private static GameObject Box(Transform parent,string name,Color color,Vector2 pos,Vector2 size){
        var go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));go.layer=parent.gameObject.layer;
        var r=(RectTransform)go.transform;r.SetParent(parent,false);r.anchorMin=r.anchorMax=new Vector2(.5f,.5f);r.anchoredPosition=pos;r.sizeDelta=size;
        go.GetComponent<Image>().color=color;return go;
    }
    private static Text TextBlock(Transform parent,string name,string value,Font font,Vector2 pos,Vector2 size,int fontsize){
        var go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Text));go.layer=parent.gameObject.layer;
        var r=(RectTransform)go.transform;r.SetParent(parent,false);r.anchoredPosition=pos;r.sizeDelta=size;
        var t=go.GetComponent<Text>();t.font=font;t.text=value;t.fontSize=fontsize;t.color=Color.white;t.alignment=TextAnchor.MiddleCenter;t.raycastTarget=false;t.resizeTextForBestFit=true;t.resizeTextMinSize=14;t.resizeTextMaxSize=fontsize;return t;
    }
    private static Button MakeButton(Transform parent,string name,string label,Font font,Vector2 pos,Vector2 size){
        var go=Box(parent,name,new Color32(235,241,242,255),pos,size);var b=go.AddComponent<Button>();b.targetGraphic=go.GetComponent<Image>();
        var t=TextBlock(go.transform,"Texto",label,font,Vector2.zero,size-new Vector2(15,15),30);t.color=new Color32(15,70,88,255);return b;
    }
}
#endif
