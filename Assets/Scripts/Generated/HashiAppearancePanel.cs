using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Lean.Gui;

public sealed class HashiAppearancePanel : MonoBehaviour
{
    public LeanButton openButton;
    public Button closeButton;
    public GameObject panel;
    public Toggle showMarkToggle;
    public RectTransform nodeContent, colorContent, widthContent;
    public HashiAppearanceOption optionTemplate;
    public Sprite originalNodeSprite;
    public Color originalNodeColor=new Color(.03f,.28f,.58f,1f);
    public Color normalOptionColor=new Color(.08f,.25f,.32f,1f);
    public Color selectedOptionColor=new Color(.08f,.61f,.35f,1f);
    private readonly List<HashiAppearanceOption> nodes=new List<HashiAppearanceOption>();
    private readonly List<Sprite> nodeValues=new List<Sprite>();
    private readonly List<HashiAppearanceOption> colors=new List<HashiAppearanceOption>();
    private readonly List<int> colorValues=new List<int>();
    private readonly List<HashiAppearanceOption> widths=new List<HashiAppearanceOption>();
    private readonly List<int> widthValues=new List<int>();
    private void Awake(){
        if(openButton==null || closeButton==null || panel==null || showMarkToggle==null || nodeContent==null || colorContent==null || widthContent==null || optionTemplate==null){
            Debug.LogError("Hashi: faltan referencias del panel de aspecto.",this);enabled=false;return;
        }
        closeButton.onClick.AddListener(Close);
        showMarkToggle.onValueChanged.AddListener(ChangeMark);
        panel.SetActive(false);
    }
    public void Open(){
        if(HashiAppearance.Settings==null){Debug.LogError("Hashi: falta la configuración de aspecto en Resources.",this);return;}
        panel.SetActive(true);showMarkToggle.SetIsOnWithoutNotify(HashiAppearance.ShowMark);
        Rebuild();
    }
    public void Close(){panel.SetActive(false);}
    private void ChangeMark(bool value){HashiAppearance.SetMark(value);HashiSfx.PlayClick();}
    private void Rebuild(){
        Clear(nodes);Clear(colors);Clear(widths);nodeValues.Clear();colorValues.Clear();widthValues.Clear();
        AddNode(null);
        var cfg=HashiAppearance.Settings;
        if(cfg.nodeSprites!=null)foreach(var s in cfg.nodeSprites)if(s!=null)AddNode(s);
        if(cfg.bridgeColors!=null)for(int i=0;i<cfg.bridgeColors.Length;i++)if(!HashiAppearance.IsReservedRed(cfg.bridgeColors[i]))AddColor(i,cfg.bridgeColors[i]);
        if(cfg.bridgeWidths!=null)for(int i=0;i<cfg.bridgeWidths.Length;i++){
            float v=cfg.bridgeWidths[i];if(!float.IsNaN(v)&&!float.IsInfinity(v)&&v>=1f&&v<=10f)AddWidth(i,v);
        }
        UpdateSelection();
        Canvas.ForceUpdateCanvases();
    }
    private static void Clear(List<HashiAppearanceOption> list){foreach(var p in list)if(p!=null){p.gameObject.SetActive(false);Destroy(p.gameObject);}list.Clear();}
    private HashiAppearanceOption NewOption(RectTransform parent,Vector2 size){
        var o=Instantiate(optionTemplate,parent);o.gameObject.SetActive(true);var r=(RectTransform)o.transform;r.sizeDelta=size;
        o.button.onClick.RemoveAllListeners();return o;
    }
    private void AddNode(Sprite sprite){
        var o=NewOption(nodeContent,new Vector2(150,150));
        o.preview.sprite=sprite!=null?sprite:originalNodeSprite;o.preview.type=Image.Type.Simple;o.preview.preserveAspect=true;
        o.preview.color=sprite!=null?Color.white:originalNodeColor;
        o.preview.rectTransform.sizeDelta=new Vector2(112,112);
        o.label.text="5";o.label.fontSize=55;
        int index=nodes.Count;nodes.Add(o);nodeValues.Add(sprite);
        o.button.onClick.AddListener(()=>{HashiAppearance.SelectNode(nodeValues[index]);HashiSfx.PlayClick();UpdateSelection();});
    }
    private void AddColor(int index,Color color){
        var o=NewOption(colorContent,new Vector2(120,90));o.preview.sprite=null;o.preview.color=new Color(color.r,color.g,color.b,1);o.preview.rectTransform.sizeDelta=new Vector2(90,12);o.label.text="";
        colors.Add(o);colorValues.Add(index);
        o.button.onClick.AddListener(()=>{HashiAppearance.SelectColor(index);HashiSfx.PlayClick();UpdateSelection();});
    }
    private void AddWidth(int index,float width){
        var o=NewOption(widthContent,new Vector2(145,90));o.preview.sprite=null;o.preview.color=HashiAppearance.BridgeColor;o.preview.rectTransform.sizeDelta=new Vector2(85,Mathf.Clamp(width*3f,3f,30f));
        o.preview.rectTransform.anchoredPosition=new Vector2(0,10);o.label.text=width.ToString("0.#");o.label.fontSize=21;o.label.rectTransform.anchoredPosition=new Vector2(0,-26);
        widths.Add(o);widthValues.Add(index);
        o.button.onClick.AddListener(()=>{HashiAppearance.SelectWidth(index);HashiSfx.PlayClick();UpdateSelection();});
    }
    private void UpdateSelection(){
        Sprite selected=HashiAppearance.NodeSprite;
        for(int i=0;i<nodes.Count;i++)nodes[i].background.color=nodeValues[i]==selected?selectedOptionColor:normalOptionColor;
        var cfg=HashiAppearance.Settings;
        int color=HashiAppearance.ColorIndex;
        if(cfg.bridgeColors==null || color<0 || color>=cfg.bridgeColors.Length || HashiAppearance.IsReservedRed(cfg.bridgeColors[color]))color=-1;
        for(int i=0;i<colors.Count;i++)colors[i].background.color=colorValues[i]==color?selectedOptionColor:normalOptionColor;
        int width=HashiAppearance.WidthIndex;
        for(int i=0;i<widths.Count;i++){widths[i].background.color=widthValues[i]==width?selectedOptionColor:normalOptionColor;widths[i].preview.color=HashiAppearance.BridgeColor;}
    }
}
