#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class HashiOrientationCheck
{
    [MenuItem("Tools/Hashi/Comprobar transformacion horizontal vertical")]
    public static void Check()
    {
        try {
            var source=new MapData(new int[20,10],"Prueba");
            source.data[17,3]=5; source.data[17,8]=3;
            var vertical=HashiOrientation.DisplayMap(source,true);
            Assert(vertical.Width()==10 && vertical.Height()==20 && vertical.data[3,17]==5 && vertical.data[8,17]==3,"mapa vertical");
            Assert(source.Width()==20 && source.Height()==10 && source.data[17,3]==5,"mapa original");
            var edge=new HashiSavedBridge(17,3,17,8,2);
            var v=HashiOrientation.ConvertBridge(edge,true);
            var h=HashiOrientation.ConvertBridge(v,true);
            Assert(v.x1==3 && v.y1==17 && v.x2==8 && v.y2==17 && v.count==2,"puente vertical");
            Assert(h.x1==edge.x1 && h.y1==edge.y1 && h.x2==edge.x2 && h.y2==edge.y2 && h.count==2,"puente original");
            var progress=new HashiProgress { hasHintError=true,hintX1=17,hintY1=3,hintX2=17,hintY2=8,hintCount=2 };
            var hint=HashiOrientation.DisplayHint(progress,true);
            Assert(hint.hintX1==3 && hint.hintY1==17 && hint.hintX2==8 && hint.hintY2==17 && hint.hintCount==2,"pista vertical");
            Assert(progress.hintX1==17 && progress.hintY1==3,"pista original");
            Debug.Log("Hashi: transformación horizontal/vertical, puentes y pista superada. Prueba también el giro en el dispositivo.");
        } catch(Exception e) { Debug.LogException(e); }
    }
    private static void Assert(bool ok,string label) { if(!ok) throw new Exception("Error en " + label); }
}
#endif
