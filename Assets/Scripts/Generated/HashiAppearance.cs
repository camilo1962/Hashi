using UnityEngine;

public static class HashiAppearance
{
    private const string NodeKey="Hashi.Aspecto.Nodo";
    private const string ColorKey="Hashi.Aspecto.Color";
    private const string WidthKey="Hashi.Aspecto.Grosor";
    private const string MarkKey="Hashi.Aspecto.MarcaCompleto";
    private static HashiAppearanceSettings cached;
    public static HashiAppearanceSettings Settings {
        get { if(cached==null)cached=Resources.Load<HashiAppearanceSettings>("HashiAppearanceSettings");return cached; }
    }
    public static string SelectedNodeName { get { return PlayerPrefs.GetString(NodeKey,""); } }
    public static int ColorIndex { get { return PlayerPrefs.GetInt(ColorKey,0); } }
    public static int WidthIndex { get { return PlayerPrefs.GetInt(WidthKey,0); } }
    public static bool ShowMark { get { return PlayerPrefs.GetInt(MarkKey,1)!=0; } }
    public static void SelectNode(Sprite sprite){PlayerPrefs.SetString(NodeKey,sprite!=null?sprite.name:"");PlayerPrefs.Save();}
    public static void SelectColor(int index){PlayerPrefs.SetInt(ColorKey,index);PlayerPrefs.Save();}
    public static void SelectWidth(int index){PlayerPrefs.SetInt(WidthKey,index);PlayerPrefs.Save();}
    public static void SetMark(bool value){PlayerPrefs.SetInt(MarkKey,value?1:0);PlayerPrefs.Save();}
    public static Sprite NodeSprite {
        get {
            var s=Settings;var key=SelectedNodeName;
            if(s==null || s.nodeSprites==null || string.IsNullOrEmpty(key))return null;
            foreach(var sprite in s.nodeSprites)if(sprite!=null && sprite.name==key)return sprite;
            return null;
        }
    }
    public static bool IsReservedRed(Color color){return color.r>.65f && color.g<.35f && color.b<.35f;}
    public static Color BridgeColor {
        get {
            var s=Settings;int i=ColorIndex;
            if(s==null || s.bridgeColors==null || i<0 || i>=s.bridgeColors.Length)return Color.white;
            Color c=s.bridgeColors[i];if(IsReservedRed(c))return Color.white;c.a=1f;return c;
        }
    }
    public static float BridgeWidth {
        get {
            var s=Settings;int i=WidthIndex;
            if(s==null || s.bridgeWidths==null || i<0 || i>=s.bridgeWidths.Length)return 2f;
            float v=s.bridgeWidths[i];return float.IsNaN(v)||float.IsInfinity(v)?2f:Mathf.Clamp(v,1f,10f);
        }
    }
}
