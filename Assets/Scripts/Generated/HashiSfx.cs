using System.Collections.Generic;
using UnityEngine;

public enum HashiSfxKind { Click, Menu, Puente, QuitarPuente, PistaError, Rendirse, Victoria }

// Usa fuentes propias: el mute de música existente no afecta a estos efectos.
public sealed class HashiSfx : MonoBehaviour
{
    private const string PrefKey="Hashi.Efectos.Activados";
    private static HashiSfx instance;
    private HashiSfxSettings settings;
    private AudioSource uiSource, actionSource;
    public static bool Enabled { get { return PlayerPrefs.GetInt(PrefKey,1)!=0; } }
    public static void Configure(HashiSfxSettings value){
        if(value==null) return;
        if(instance==null){
            var go=new GameObject("Hashi Efectos (persistente)");
            instance=go.AddComponent<HashiSfx>();
            DontDestroyOnLoad(go);
        }
        instance.settings=value;
    }
    private void Awake(){
        if(instance!=null && instance!=this){Destroy(gameObject);return;}
        instance=this;
        uiSource=gameObject.AddComponent<AudioSource>();
        actionSource=gameObject.AddComponent<AudioSource>();
        uiSource.playOnAwake=false;actionSource.playOnAwake=false;
        uiSource.spatialBlend=0f;actionSource.spatialBlend=0f;
        uiSource.ignoreListenerPause=true;actionSource.ignoreListenerPause=true;
    }
    private void OnDestroy(){if(instance==this)instance=null;}
    public static void SetEnabled(bool enabled){
        PlayerPrefs.SetInt(PrefKey,enabled?1:0); PlayerPrefs.Save();
        if(!enabled && instance!=null){instance.uiSource.Stop();instance.actionSource.Stop();}
    }
    public static void PlayClick(){Play(HashiSfxKind.Click);}
    public static void PlayMenu(){Play(HashiSfxKind.Menu);}
    public static void Play(HashiSfxKind kind){
        if(!Enabled || instance==null || instance.settings==null)return;
        var s=instance.settings;AudioClip clip=null;float volume=1f;
        switch(kind){
            case HashiSfxKind.Click:clip=s.click;volume=s.volumenClick;break;
            case HashiSfxKind.Menu:clip=s.menu;volume=s.volumenMenu;break;
            case HashiSfxKind.Puente:clip=s.puente;volume=s.volumenPuente;break;
            case HashiSfxKind.QuitarPuente:clip=s.quitarPuente;volume=s.volumenQuitar;break;
            case HashiSfxKind.PistaError:clip=s.pistaError;volume=s.volumenPista;break;
            case HashiSfxKind.Rendirse:clip=s.rendirse;volume=s.volumenRendirse;break;
            case HashiSfxKind.Victoria:clip=s.victoria;volume=s.volumenVictoria;break;
        }
        if(clip==null)return;
        var source=(kind==HashiSfxKind.Click || kind==HashiSfxKind.Menu) ? instance.uiSource : instance.actionSource;
        source.Stop(); // Evita acumular clics o sonidos de puentes en el móvil.
        source.PlayOneShot(clip,Mathf.Clamp01(s.volumenGeneral)*Mathf.Clamp01(volume));
    }
    // 1: se ha añadido una línea; -1: se ha quitado; 0: ningún cambio.
    public static int ClassifyBridgeChange(List<HashiSavedBridge> before,List<HashiSavedBridge> after){
        int a=0,b=0;
        if(before!=null)foreach(var edge in before)if(edge!=null)a+=edge.count;
        if(after!=null)foreach(var edge in after)if(edge!=null)b+=edge.count;
        return b>a ? 1 : b<a ? -1 : 0;
    }
    public static void PlayBridgeChange(List<HashiSavedBridge> before,List<HashiSavedBridge> after,bool solved){
        if(solved){Play(HashiSfxKind.Victoria);return;}
        int change=ClassifyBridgeChange(before,after);
        if(change>0)Play(HashiSfxKind.Puente);
        else if(change<0)Play(HashiSfxKind.QuitarPuente);
    }
}
