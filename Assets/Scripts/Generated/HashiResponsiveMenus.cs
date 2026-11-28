using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Se instala en el Canvas de cada menú. Solo cambia instancias de la escena en Play.
public sealed class HashiResponsiveMenus : MonoBehaviour
{
    public enum MenuKind { MainMenu, GeneratedSelect }
    [Serializable]
    public sealed class PortraitElement
    {
        public Vector2 position;
        public float scale;
        [Tooltip("0 conserva el ancho original del elemento.")]
        public float width;
        public PortraitElement(float x,float y,float s,float w=0f){position=new Vector2(x,y);scale=s;width=w;}
    }

    [Header("Referencias de la escena (asignadas por el instalador)")]
    public MenuKind menuKind;
    public RectTransform mainTitle, mainButtons, mainTop, mainTopButtons;
    public HashiGeneratedMenu generatedMenu;
    public RectTransform generatedHeading, confirmationQuestion;
    public Button recordsButton;

    [Header("Ajustes de orientación")]
    [Range(.5f,1f)] public float safeAreaUsage=.92f;
    [Tooltip("Evita ampliar excesivamente el diseño horizontal en pantallas grandes.")]
    public float maxLandscapeScale=1.5f;
    [Tooltip("Los siguientes valores usan un diseño base de 1000 x 1500 unidades.")]
    public PortraitElement mainTitleLayout=new PortraitElement(0,520,1,900);
    public PortraitElement mainButtonsLayout=new PortraitElement(0,-100,1.6f);
    public PortraitElement mainTopButtonsLayout=new PortraitElement(70,0,1);
    public PortraitElement headingLayout=new PortraitElement(0,550,1,900);
    public PortraitElement difficultyTitleLayout=new PortraitElement(0,420,1,900);
    public PortraitElement difficultyOne=new PortraitElement(-230,270,1.25f);
    public PortraitElement difficultyTwo=new PortraitElement(230,270,1.25f);
    public PortraitElement difficultyThree=new PortraitElement(-230,130,1.25f);
    public PortraitElement difficultyFour=new PortraitElement(230,130,1.25f);
    public PortraitElement progressLayout=new PortraitElement(0,-15,1,900);
    public PortraitElement continueLayout=new PortraitElement(0,-165,1.2f);
    public PortraitElement newLayout=new PortraitElement(0,-305,1.2f);
    public PortraitElement messageLayout=new PortraitElement(0,-430,1,900);
    public PortraitElement backLayout=new PortraitElement(0,-555,1.2f);
    public PortraitElement recordsLayout=new PortraitElement(260,-555,1.1f);
    public PortraitElement originalsLayout=new PortraitElement(0,-685,1.2f);
    public PortraitElement questionLayout=new PortraitElement(0,170,1,900);
    public PortraitElement confirmLayout=new PortraitElement(0,-10,1.2f);
    public PortraitElement cancelLayout=new PortraitElement(0,-160,1.2f);

    private struct Original
    {
        public Vector2 position, size, anchorMin, anchorMax;
        public Vector3 scale;
    }
    private readonly Dictionary<RectTransform,Original> originals=new Dictionary<RectTransform,Original>();
    private Canvas canvas;
    private RectTransform root;
    private int lastWidth=-1,lastHeight=-1;
    private Rect lastSafe;
    private float lastScale=-1f;
    private bool initialized;

    private void Awake()
    {
        canvas=GetComponent<Canvas>(); root=transform as RectTransform;
        if(canvas==null || root==null){Debug.LogError("Hashi: falta el Canvas en el menú adaptable.",this); enabled=false; return;}
        if(menuKind==MenuKind.MainMenu){
            Remember(mainTitle); Remember(mainButtons); Remember(mainTop); Remember(mainTopButtons);
        } else {
            if(generatedMenu==null || generatedMenu.difficultyButtons==null || generatedMenu.difficultyButtons.Length!=4){
                Debug.LogError("Hashi: faltan las referencias del menú automático. Ejecuta el instalador.",this); enabled=false; return;
            }
            Remember(generatedHeading); Remember(TextRect(generatedMenu.titleText));
            foreach(var b in generatedMenu.difficultyButtons) Remember(ButtonRect(b));
            Remember(TextRect(generatedMenu.infoText)); Remember(ButtonRect(recordsButton)); Remember(ButtonRect(generatedMenu.continueButton));
            Remember(ButtonRect(generatedMenu.newButton)); Remember(TextRect(generatedMenu.messageText));
            Remember(ButtonRect(generatedMenu.backButton)); Remember(ButtonRect(generatedMenu.legacyButton));
            Remember(confirmationQuestion); Remember(ButtonRect(generatedMenu.confirmButton)); Remember(ButtonRect(generatedMenu.cancelButton));
        }
        initialized=true;
        EnableRotation();
    }
    private static void EnableRotation()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        Screen.autorotateToPortrait=true;
        Screen.autorotateToPortraitUpsideDown=false;
        Screen.autorotateToLandscapeLeft=true;
        Screen.autorotateToLandscapeRight=true;
        Screen.orientation=ScreenOrientation.AutoRotation;
#endif
    }
    private void Start(){ if(initialized){ EnableRotation(); Refresh(); } }
    private void LateUpdate()
    {
        if(!initialized) return;
        if(lastWidth!=Screen.width || lastHeight!=Screen.height || lastSafe!=Screen.safeArea || !Mathf.Approximately(lastScale,canvas.scaleFactor)) Refresh();
    }
    private void OnDestroy()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if(initialized){
            // Las escenas que todavía no están adaptadas permanecen horizontales.
            Screen.autorotateToPortrait=false;
            Screen.autorotateToPortraitUpsideDown=false;
            Screen.autorotateToLandscapeLeft=true;
            Screen.autorotateToLandscapeRight=true;
            Screen.orientation=ScreenOrientation.AutoRotation;
        }
#endif
    }
    private static RectTransform TextRect(Text t){return t!=null ? t.rectTransform : null;}
    private static RectTransform ButtonRect(Button b){return b!=null ? b.transform as RectTransform : null;}
    private void Remember(RectTransform r)
    {
        if(r==null || originals.ContainsKey(r)) return;
        originals.Add(r,new Original { position=r.anchoredPosition, size=r.sizeDelta, scale=r.localScale, anchorMin=r.anchorMin, anchorMax=r.anchorMax });
    }
    private void Restore(RectTransform r)
    {
        if(r==null || !originals.ContainsKey(r)) return;
        Original o=originals[r]; r.anchorMin=o.anchorMin; r.anchorMax=o.anchorMax;
        r.sizeDelta=o.size; r.anchoredPosition=o.position; r.localScale=o.scale;
    }
    private void Refresh()
    {
        if(Screen.width<=0 || Screen.height<=0) return;
        Canvas.ForceUpdateCanvases();
        lastWidth=Screen.width; lastHeight=Screen.height; lastSafe=Screen.safeArea; lastScale=canvas.scaleFactor;
        // Las dos escenas usan un canvas a pantalla completa; su centro es el origen de sus elementos.
        Vector2 rootSize=root.rect.size;
        Vector2 center=new Vector2((lastSafe.center.x/Screen.width-.5f)*rootSize.x,(lastSafe.center.y/Screen.height-.5f)*rootSize.y);
        Vector2 safeSize=new Vector2(lastSafe.width/Screen.width*rootSize.x,lastSafe.height/Screen.height*rootSize.y);
        foreach(var r in new List<RectTransform>(originals.Keys)) Restore(r);
        if(Screen.height<=Screen.width){
            float fit=Mathf.Max(.01f,Mathf.Min(Mathf.Max(.01f,maxLandscapeScale),Mathf.Min(safeSize.x/1920f,safeSize.y/1080f)));
            foreach(var entry in originals){
                var r=entry.Key; var o=entry.Value;
                // Solo los elementos que son hijos directos del Canvas o del panel modal.
                if(r==mainTopButtons) continue;
                r.anchoredPosition=center+o.position*fit;
                r.localScale=o.scale*fit;
            }
            return;
        }
        float s=Mathf.Max(.01f,Mathf.Min(safeSize.x/1000f,safeSize.y/1500f)*Mathf.Clamp(safeAreaUsage,.5f,1f));
        if(menuKind==MenuKind.MainMenu){
            Place(mainTitle,mainTitleLayout,center,s); Place(mainButtons,mainButtonsLayout,center,s);
            if(mainTop!=null){
                var top=new PortraitElement(0,safeSize.y/(2f*s)-65f,1);
                Place(mainTop,top,center,s);
                // RightButtons es hijo de Top: se sitúa respecto a este, sin aplicar s dos veces.
                PlaceNested(mainTopButtons,mainTopButtonsLayout);
            }
        } else {
            Place(generatedHeading,headingLayout,center,s);
            Place(TextRect(generatedMenu.titleText),difficultyTitleLayout,center,s);
            var d=generatedMenu.difficultyButtons;
            Place(ButtonRect(d[0]),difficultyOne,center,s); Place(ButtonRect(d[1]),difficultyTwo,center,s);
            Place(ButtonRect(d[2]),difficultyThree,center,s); Place(ButtonRect(d[3]),difficultyFour,center,s);
            Place(TextRect(generatedMenu.infoText),progressLayout,center,s);
            Place(ButtonRect(generatedMenu.continueButton),continueLayout,center,s);
            Place(ButtonRect(generatedMenu.newButton),newLayout,center,s);
            Place(TextRect(generatedMenu.messageText),messageLayout,center,s);
            Place(ButtonRect(generatedMenu.backButton),backLayout,center,s);
            Place(ButtonRect(recordsButton),recordsLayout,center,s);
            Place(ButtonRect(generatedMenu.legacyButton),originalsLayout,center,s);
            Place(confirmationQuestion,questionLayout,center,s);
            Place(ButtonRect(generatedMenu.confirmButton),confirmLayout,center,s);
            Place(ButtonRect(generatedMenu.cancelButton),cancelLayout,center,s);
        }
    }
    private void Place(RectTransform r,PortraitElement spec,Vector2 center,float scale)
    {
        if(r==null || spec==null || !originals.ContainsKey(r)) return;
        var o=originals[r]; r.anchorMin=r.anchorMax=new Vector2(.5f,.5f);
        r.anchoredPosition=center+spec.position*scale;
        if(spec.width>0f) r.sizeDelta=new Vector2(spec.width,o.size.y);
        r.localScale=o.scale*(spec.scale*scale);
    }
    private void PlaceNested(RectTransform r,PortraitElement spec)
    {
        if(r==null || spec==null || !originals.ContainsKey(r)) return;
        var o=originals[r]; r.anchorMin=r.anchorMax=new Vector2(.5f,.5f);
        r.anchoredPosition=spec.position; r.localScale=o.scale*spec.scale;
        if(spec.width>0f) r.sizeDelta=new Vector2(spec.width,o.size.y);
    }
}
