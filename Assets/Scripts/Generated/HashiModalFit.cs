using UnityEngine;

// Mantiene un panel editable dentro del área segura, tanto en horizontal como en vertical.
public sealed class HashiModalFit : MonoBehaviour
{
    public RectTransform content;
    [Range(.5f,1f)] public float safeAreaUsage=.92f;
    public float maxScale=1.5f;
    private Canvas canvas;
    private RectTransform root;
    private int previousWidth=-1,previousHeight=-1;
    private Rect previousSafe;
    private float previousScale=-1;
    private void Awake(){canvas=GetComponentInParent<Canvas>(); if(canvas!=null) root=canvas.transform as RectTransform;}
    private void OnEnable(){previousWidth=-1;}
    private void LateUpdate(){
        if(canvas==null || root==null || content==null || Screen.width<=0 || Screen.height<=0) return;
        if(previousWidth==Screen.width && previousHeight==Screen.height && previousSafe==Screen.safeArea && Mathf.Approximately(previousScale,canvas.scaleFactor)) return;
        Canvas.ForceUpdateCanvases();
        previousWidth=Screen.width; previousHeight=Screen.height; previousSafe=Screen.safeArea; previousScale=canvas.scaleFactor;
        Vector2 rootSize=root.rect.size;
        Vector2 safeSize=new Vector2(previousSafe.width/Screen.width*rootSize.x,previousSafe.height/Screen.height*rootSize.y);
        Vector2 center=new Vector2((previousSafe.center.x/Screen.width-.5f)*rootSize.x,(previousSafe.center.y/Screen.height-.5f)*rootSize.y);
        Vector2 size=content.rect.size;
        if(size.x<=0 || size.y<=0) return;
        float s=Mathf.Max(.01f,Mathf.Min(Mathf.Max(.01f,maxScale),Mathf.Min(safeSize.x/size.x,safeSize.y/size.y)*Mathf.Clamp(safeAreaUsage,.5f,1f)));
        content.anchorMin=content.anchorMax=new Vector2(.5f,.5f);
        content.anchoredPosition=center; content.localScale=new Vector3(s,s,1);
    }
}
