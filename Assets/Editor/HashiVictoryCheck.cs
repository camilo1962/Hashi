#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;
public static class HashiVictoryCheck {
    [MenuItem("Tools/Hashi/Verificar transiciones de celebracion")]
    public static void Check(){
        try {
            var tracker=new HashiVictoryTracker();
            var p=new HashiProgress{difficulty=0,levelIndex=0,solved=false};
            Assert(!tracker.Observe(p),"inicio"); p.solved=true;Assert(tracker.Observe(p),"victoria");
            Assert(!tracker.Observe(p),"giro o actualización");
            var restored=new HashiVictoryTracker();Assert(!restored.Observe(p),"reabrir resuelto");
            p.levelIndex++;p.solved=false;Assert(!tracker.Observe(p),"siguiente");p.solved=true;Assert(tracker.Observe(p),"siguiente victoria");
            p.solved=false;Assert(!tracker.Observe(p),"reinicio");p.solved=true;Assert(tracker.Observe(p),"resuelto tras reinicio");
            tracker.Observe(null);Assert(!tracker.Observe(p),"volver a entrar");
            Debug.Log("Hashi: transiciones de victoria, reanudación, giro y reinicio verificadas. Prueba la animación y los controles en Play y Android.");
        } catch(Exception e){Debug.LogException(e);}
    }
    private static void Assert(bool test,string name){if(!test)throw new Exception("Error en "+name);}
}
#endif
