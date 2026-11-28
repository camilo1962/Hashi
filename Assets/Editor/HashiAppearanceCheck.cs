#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
public static class HashiAppearanceCheck
{
    [MenuItem("Tools/Hashi/Verificar personalizacion de tablero")]
    public static void Check(){
        try{
            var cfg=AssetDatabase.LoadAssetAtPath<HashiAppearanceSettings>("Assets/Resources/HashiAppearanceSettings.asset");
            Assert(cfg!=null,"configuración");
            Assert(cfg.nodeSprites!=null && cfg.nodeSprites.Length>0,"array de nodos");
            var names=new HashSet<string>();int count=0;
            foreach(var sprite in cfg.nodeSprites){if(sprite==null)continue;Assert(names.Add(sprite.name),"nombres de sprite duplicados: "+sprite.name);count++;}
            Assert(count>0,"sprites asignados");
            Assert(cfg.bridgeColors!=null && cfg.bridgeColors.Length>0,"colores");
            Assert(cfg.bridgeWidths!=null && cfg.bridgeWidths.Length>0,"grosores");
            Assert(HashiAppearance.IsReservedRed(Color.red),"rojo reservado");
            Assert(!HashiAppearance.IsReservedRed(Color.white),"blanco permitido");
            foreach(var color in cfg.bridgeColors)if(HashiAppearance.IsReservedRed(color))Debug.LogWarning("Hashi: un color rojo reservado no aparecerá como opción de puente.");
            foreach(var width in cfg.bridgeWidths)if(float.IsNaN(width)||float.IsInfinity(width)||width<1||width>10)Debug.LogWarning("Hashi: un grosor fuera de 1–10 no aparecerá en el panel.");
            Debug.Log("Hashi: catálogo y reserva de rojo verificados; "+count+" sprites disponibles. Prueba panel y tablero en Play y Android.");
        }catch(Exception e){Debug.LogException(e);}
    }
    private static void Assert(bool ok,string what){if(!ok)throw new Exception("Hashi: error en "+what);}
}
#endif
