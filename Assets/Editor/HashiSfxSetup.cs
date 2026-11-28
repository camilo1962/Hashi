#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class HashiSfxSetup
{
    private const string Folder="Assets/HashiConfiguracion";
    private const string BankPath=Folder+"/Efectos.asset";
    [MenuItem("Tools/Hashi/Instalar efectos de sonido")]
    public static void Install(){
        if(!EditorUtility.DisplayDialog("Hashi","Se añadirá un botón editable de efectos a MainMenu, GeneratedSelect y Game y una configuración de audio compartida. No se sustituirán las escenas ni los prefabs. Haz antes una copia del proyecto.","Continuar","Cancelar"))return;
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        string previous=SceneManager.GetActiveScene().path;
        try{
            Sprite on=Load<Sprite>("03f56c580d0c44cc2b7b689d55a9e7f7","efectosOn.png");
            Sprite off=Load<Sprite>("8b412dad500594e1db126ea9eecb0e6e","efectosOff.png");
            var bank=GetBank();
            InstallScene("Assets/Scenes/MainMenu.unity","TopUI/RightButtons",false,bank,on,off);
            InstallScene("Assets/Scenes/GeneratedSelect.unity",null,true,bank,on,off);
            InstallScene("Assets/Scenes/Game.unity","Top/RightButtons",false,bank,on,off);
            if(!string.IsNullOrEmpty(previous)&&System.IO.File.Exists(previous))EditorSceneManager.OpenScene(previous,OpenSceneMode.Single);
            Debug.Log("Hashi: efectos y botones instalados en MainMenu, GeneratedSelect y Game. Música y efectos son independientes.");
            EditorUtility.DisplayDialog("Hashi","Efectos instalados. Ajusta los clips y volúmenes en Assets/HashiConfiguracion/Efectos y prueba las tres escenas y Android.","Aceptar");
        }catch(Exception e){Debug.LogException(e);EditorUtility.DisplayDialog("Hashi","Instalación incompleta. Algunas escenas podrían haberse guardado. Revisa la consola y restaura la copia si es necesario.\n"+e.Message,"Aceptar");}
    }
    private static T Load<T>(string guid,string label) where T:UnityEngine.Object{
        string path=AssetDatabase.GUIDToAssetPath(guid);
        var value=string.IsNullOrEmpty(path)?null:AssetDatabase.LoadAssetAtPath<T>(path);
        if(value==null)throw new Exception("No se encontró o importó "+label+". Comprueba que se conserva su archivo .meta.");
        return value;
    }
    private static HashiSfxSettings GetBank(){
        var existing=AssetDatabase.LoadAssetAtPath<HashiSfxSettings>(BankPath);
        if(existing!=null)return existing; // No se sobrescribe ninguna personalización anterior.
        if(AssetDatabase.LoadMainAssetAtPath(BankPath)!=null)throw new Exception("Ya existe un recurso distinto en "+BankPath);
        var bank=ScriptableObject.CreateInstance<HashiSfxSettings>();
        bank.click=Load<AudioClip>("de82ae588911f419889fb2a420096e77","clickBoton.mp3");
        bank.menu=Load<AudioClip>("b2eac8720094b44bf81e1541449d0905","menu.mp3");
        bank.puente=Load<AudioClip>("2f27c8df01c2043f195bf6d2329a6fc9","puente.wav");
        bank.quitarPuente=Load<AudioClip>("856dcffa309bb460e8b3f2b43b783a56","qutarPuente.mp3");
        bank.pistaError=Load<AudioClip>("e989c6cdad65e45e1ae851323ee0e4d7","señalarErrorPista.mp3");
        bank.rendirse=Load<AudioClip>("32fbb7cc630dd4b75803a50c9b1a5d3f","meRindo.mp3");
        bank.victoria=Load<AudioClip>("78c219f8936994cc98e96419e5eadc72","victoria.mp3");
        if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets","HashiConfiguracion");
        AssetDatabase.CreateAsset(bank,BankPath);AssetDatabase.SaveAssets();
        return bank;
    }
    private static void InstallScene(string path,string groupPath,bool selector,HashiSfxSettings bank,Sprite on,Sprite off){
        var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
        Canvas canvas=null;
        foreach(var root in scene.GetRootGameObjects())if(root.name=="Canvas")canvas=root.GetComponent<Canvas>();
        if(canvas==null)throw new Exception("Falta Canvas en "+path);
        var manager=canvas.GetComponent<HashiSfxScene>();
        if(manager==null)manager=canvas.gameObject.AddComponent<HashiSfxScene>();
        if(manager.settings==null)manager.settings=bank;
        var toggles=canvas.GetComponentsInChildren<HashiSfxToggle>(true);
        if(toggles.Length>1)throw new Exception("Hay varios botones de efectos en "+path+"; revisa la escena.");
        if(toggles.Length==1){
            var old=toggles[0];
            if(old.button==null || old.image==null || old.onSprite==null || old.offSprite==null)throw new Exception("El botón de efectos existente tiene referencias incompletas en "+path);
            Debug.Log("Hashi: botón de efectos existente conservado en "+path);
        }else{
            Transform parent=selector ? canvas.transform : canvas.transform.Find(groupPath);
            if(parent==null)throw new Exception("Falta "+groupPath+" en "+path);
            if(parent.Find("Boton Efectos")!=null)throw new Exception("Ya existe Boton Efectos sin componente en "+path);
            var go=new GameObject("Boton Efectos",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image),typeof(Button));
            go.layer=canvas.gameObject.layer;
            var rect=go.GetComponent<RectTransform>();rect.SetParent(parent,false);rect.sizeDelta=new Vector2(80,80);
            var image=go.GetComponent<Image>();image.sprite=on;image.preserveAspect=true;
            var button=go.GetComponent<Button>();button.targetGraphic=image;
            var toggle=go.AddComponent<HashiSfxToggle>();toggle.button=button;toggle.image=image;toggle.onSprite=on;toggle.offSprite=off;toggle.fitSelectorSafeArea=selector;
            if(selector){rect.anchorMin=rect.anchorMax=Vector2.one;rect.anchoredPosition=new Vector2(-65,-65);}
        }
        EditorSceneManager.MarkSceneDirty(scene);
        if(!EditorSceneManager.SaveScene(scene))throw new Exception("No se pudo guardar "+path);
    }
}
#endif
