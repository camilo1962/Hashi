#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class HashiSfxCheck
{
    [MenuItem("Tools/Hashi/Verificar efectos de sonido")]
    public static void Check(){
        try{
            var empty=new List<HashiSavedBridge>();
            var one=new List<HashiSavedBridge>{new HashiSavedBridge(0,0,1,0,1)};
            var two=new List<HashiSavedBridge>{new HashiSavedBridge(0,0,1,0,2)};
            Assert(HashiSfx.ClassifyBridgeChange(empty,empty)==0,"sin cambio");
            Assert(HashiSfx.ClassifyBridgeChange(empty,one)==1,"añadir puente");
            Assert(HashiSfx.ClassifyBridgeChange(one,two)==1,"añadir segunda línea");
            Assert(HashiSfx.ClassifyBridgeChange(two,empty)==-1,"quitar puente doble");
            var bank=AssetDatabase.LoadAssetAtPath<HashiSfxSettings>("Assets/HashiConfiguracion/Efectos.asset");
            Assert(bank!=null,"configuración");
            Assert(bank.click!=null && bank.menu!=null && bank.puente!=null && bank.quitarPuente!=null && bank.pistaError!=null && bank.rendirse!=null && bank.victoria!=null,"clips asignados");
            Debug.Log("Hashi: clasificación de puentes y siete clips de efectos verificados. Prueba audio, botones y persistencia en Play y Android.");
        }catch(Exception e){Debug.LogException(e);}
    }
    private static void Assert(bool value,string name){if(!value)throw new Exception("Hashi: error en "+name);}
}
#endif
