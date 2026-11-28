using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Lean.Gui;

public class Block : GridPrefab
{
    // 在网格中的位置
    // public int x, y;

    public const int STATE_NORMAL = 1, STATE_DISABLED = 0, STATE_MARKED = 2;
    // public Color normalColor, markColor;
    public int state = STATE_DISABLED;

    // public Color normalColor, markedColor;
    public ColorBlock normalColors, markedColors; 

    [SerializeField] private LeanButton button;
    [SerializeField] private Image image;
    [SerializeField] private RectTransform rect;
    [SerializeField] private Text countText;

    public int targetCount, currentCount;
    private GameObject completedMarker;
    private Sprite markerSprite;
    private bool customAppearance;

    private void Awake() {



    }

    public void Init(int x, int y, int count = 0){

        // Data
        SetPosition(x,y);

        currentCount = 0;
        SetupAppearance();
        SetTargetCount(count);

        // Present
        rect.sizeDelta = new Vector2(Settings.BLOCK_SIZE, Settings.BLOCK_SIZE);
        // rect.anchoredPosition = Utils.GetBlockPosition(this);
        countText.fontSize = Settings.BLOCK_SIZE / 2;
    }

    public void SetState(int i){
        state = i;
        switch(state){
            case STATE_DISABLED:
                button.interactable = false;
                if(completedMarker!=null) completedMarker.SetActive(false);
                break;
            case STATE_NORMAL:
            case STATE_MARKED:
                button.interactable = true;
                RefreshColor();
                break;
        }
    }

    public bool IsEnabled(){
        return state == STATE_NORMAL;
    }


    public void ChangeCount(int delta){
        currentCount += delta;
        RefreshColor();
    }

    // Verde significa que el número de puentes coincide, no que la solución sea correcta.
    private void RefreshColor(){
        if (state == STATE_DISABLED || button == null) return;
        if (customAppearance && targetCount > 0){
            var sprite=HashiAppearance.NodeSprite;
            if(sprite!=null){
                var colors=button.colors;
                colors.normalColor=Color.white; colors.highlightedColor=Color.white;
                colors.pressedColor=new Color(.85f,.85f,.85f,1f); colors.selectedColor=Color.white;
                colors.disabledColor=Color.white; colors.colorMultiplier=1f;
                button.colors=colors;
            }else button.colors=normalColors;
            bool show=HashiAppearance.ShowMark && currentCount==targetCount;
            if(show && completedMarker==null) CreateCompletedMarker();
            if(completedMarker!=null) completedMarker.SetActive(show);
            return;
        }
        if (targetCount <= 0){
            // Los nodos sin cifra del editor conservan su marcado manual.
            button.colors = state == STATE_MARKED ? markedColors : normalColors;
            return;
        }
        if (currentCount == targetCount){
            var completedColors = markedColors;
            // Mantener el verde durante la pulsación y al seleccionar el nodo.
            completedColors.pressedColor = markedColors.normalColor;
            completedColors.selectedColor = markedColors.normalColor;
            button.colors = completedColors;
        } else {
            button.colors = normalColors;
        }
    }

    // No modifica el prefab: el indicador se crea solo en los nodos automáticos.
    private void SetupAppearance(){
        customAppearance=HashiGeneratedSession.Active && HashiAppearance.Settings!=null;
        if(!customAppearance || button==null || rect==null)return;
        var target=button.targetGraphic as Image;
        if(target==null) target=image;
        if(target==null){customAppearance=false;return;}
        markerSprite=target.sprite;
        Sprite selected=HashiAppearance.NodeSprite;
        if(selected!=null){target.sprite=selected;target.type=Image.Type.Simple;target.preserveAspect=true;}
        // Contorno oscuro para leer el número también sobre los sprites claros.
        if(countText!=null && countText.GetComponent<Outline>()==null){
            var outline=countText.gameObject.AddComponent<Outline>();outline.effectColor=new Color(0,0,0,.85f);outline.effectDistance=new Vector2(1,-1);
        }
    }
    // Se crea solo al completar un nodo para reducir objetos innecesarios.
    private void CreateCompletedMarker(){
        completedMarker=new GameObject("Marca completado",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));
        completedMarker.layer=gameObject.layer;
        var r=(RectTransform)completedMarker.transform;r.SetParent(rect,false);
        r.anchorMin=r.anchorMax=new Vector2(1,1);r.anchoredPosition=new Vector2(-7,-7);r.sizeDelta=new Vector2(16,16);
        var bg=completedMarker.GetComponent<Image>();bg.sprite=markerSprite;bg.type=Image.Type.Simple;bg.color=new Color(.05f,.62f,.21f,1);bg.raycastTarget=false;
        MarkerStroke(r,new Vector2(-2,-1),new Vector2(5,2),-45f);
        MarkerStroke(r,new Vector2(2,0),new Vector2(8,2),45f);
        completedMarker.SetActive(false);
    }
    private static void MarkerStroke(Transform parent,Vector2 pos,Vector2 size,float angle){
        var go=new GameObject("Trazo",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));
        go.layer=parent.gameObject.layer;var r=(RectTransform)go.transform;r.SetParent(parent,false);
        r.anchoredPosition=pos;r.sizeDelta=size;r.localRotation=Quaternion.Euler(0,0,angle);
        var img=go.GetComponent<Image>();img.color=Color.white;img.raycastTarget=false;
    }

    public bool Complete(){
        return currentCount == targetCount;
    }

    public void SetTargetCount(int i){
        targetCount = i;
        countText.text = targetCount + "";
        RefreshColor();
    }


}
