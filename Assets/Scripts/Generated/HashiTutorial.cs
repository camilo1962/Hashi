using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[Serializable]
public sealed class HashiTutorialPage
{
    public string title;
    [TextArea(4,12)] public string body;
    public HashiTutorialPage(string title,string body){this.title=title;this.body=body;}
}

// Textos y controles editables en la escena Tutorial.
public sealed class HashiTutorial : MonoBehaviour
{
    public RectTransform safePanel;
    public Text titleText, bodyText, pageText, nextLabel;
    public Button previousButton, nextButton, exitButton;
    public HashiTutorialPage[] pages;
    private int index;
    private int lastWidth=-1,lastHeight=-1;
    private Rect lastSafe;
    private void Awake(){
        if(safePanel==null || titleText==null || bodyText==null || pageText==null || nextLabel==null || previousButton==null || nextButton==null || exitButton==null || pages==null || pages.Length==0){
            Debug.LogError("Hashi: faltan referencias o páginas del tutorial.",this);enabled=false;return;
        }
        previousButton.onClick.AddListener(Previous);
        nextButton.onClick.AddListener(Next);
        exitButton.onClick.AddListener(Exit);
        Show();
    }
    private void Start(){
#if UNITY_ANDROID && !UNITY_EDITOR
        Screen.autorotateToPortrait=true;
        Screen.autorotateToPortraitUpsideDown=false;
        Screen.autorotateToLandscapeLeft=true;
        Screen.autorotateToLandscapeRight=true;
        Screen.orientation=ScreenOrientation.AutoRotation;
#endif
        FitSafeArea();
    }
    private void LateUpdate(){
        if(lastWidth!=Screen.width || lastHeight!=Screen.height || lastSafe!=Screen.safeArea)FitSafeArea();
    }
    private void FitSafeArea(){
        if(Screen.width<=0 || Screen.height<=0)return;
        lastWidth=Screen.width;lastHeight=Screen.height;lastSafe=Screen.safeArea;
        safePanel.anchorMin=new Vector2(lastSafe.xMin/Screen.width,lastSafe.yMin/Screen.height);
        safePanel.anchorMax=new Vector2(lastSafe.xMax/Screen.width,lastSafe.yMax/Screen.height);
        safePanel.offsetMin=Vector2.zero;safePanel.offsetMax=Vector2.zero;
    }
    private void Show(){
        index=Mathf.Clamp(index,0,pages.Length-1);
        var page=pages[index];titleText.text=page!=null?page.title:"";bodyText.text=page!=null?page.body:"";
        pageText.text=(index+1)+" / "+pages.Length;
        previousButton.interactable=index>0;
        nextLabel.text=index==pages.Length-1 ? "Terminar" : "Siguiente";
    }
    public void Previous(){if(index>0){index--;Show();}}
    public void Next(){if(index+1<pages.Length){index++;Show();}else Exit();}
    public void Exit(){SceneManager.LoadScene("MainMenu");}
}
