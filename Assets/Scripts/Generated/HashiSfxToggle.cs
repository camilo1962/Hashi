using UnityEngine;
using UnityEngine.UI;

// Botón editable, independiente del control de música.
public sealed class HashiSfxToggle : MonoBehaviour
{
    public Button button;
    public Image image;
    public Sprite onSprite, offSprite;
    [Tooltip("Solo para el botón situado directamente en GeneratedSelect.")]
    public bool fitSelectorSafeArea;
    private Canvas canvas;
    private void Awake(){
        if(button==null || image==null){Debug.LogError("Hashi: faltan referencias del botón de efectos.",this);enabled=false;return;}
        canvas=GetComponentInParent<Canvas>();
        button.onClick.AddListener(Toggle);
        Refresh();
    }
    private void LateUpdate(){
        Refresh();
        if(!fitSelectorSafeArea || canvas==null)return;
        float scale=Mathf.Max(.001f,canvas.scaleFactor); Rect safe=Screen.safeArea;
        float width=safe.width/scale;
        var rect=transform as RectTransform;
        rect.anchorMin=rect.anchorMax=new Vector2(1f,1f);rect.pivot=new Vector2(.5f,.5f);
        float size=Mathf.Clamp(width*.06f,55f,100f);
        rect.sizeDelta=Vector2.one*size;
        rect.anchoredPosition=new Vector2(-(Screen.width-safe.xMax)/scale-size*.65f,-(Screen.height-safe.yMax)/scale-size*.65f);
    }
    public void Toggle(){HashiSfx.SetEnabled(!HashiSfx.Enabled);Refresh();}
    private void Refresh(){image.sprite=HashiSfx.Enabled?onSprite:offSprite;}
}
