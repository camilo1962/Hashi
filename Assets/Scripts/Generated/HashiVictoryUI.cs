using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Lean.Gui;

// Observa únicamente transiciones reales; abrir o girar un tablero ya resuelto no es otra victoria.
public sealed class HashiVictoryTracker
{
    private bool initialized, previousSolved;
    private int difficulty, level;
    public bool Observe(HashiProgress p)
    {
        if(p==null){ initialized=false; return false; }
        bool same=initialized && difficulty==p.difficulty && level==p.levelIndex;
        bool won=same && !previousSolved && p.solved;
        initialized=true; difficulty=p.difficulty; level=p.levelIndex; previousSolved=p.solved;
        return won;
    }
}

public sealed class HashiVictoryUI : MonoBehaviour
{
    [Header("Referencias editables")]
    public Text streakText;
    public RectTransform confettiLayer;
    public RectTransform victoryButtons;
    public LeanButton nextButton, milestoneButton, exitButton;
    [Header("Confeti para UI")]
    public Sprite[] sprites;
    [Range(8,250)] public int pieces=200;
    [Range(1f,8f)] public float duration=3.6f;
    [Range(5f,50f)] public float pieceSize=22f;
    [Range(.3f,2f)] public float speed=1f;
    public Color[] colors={new Color(1,.3f,.3f),new Color(1,.8f,.15f),new Color(.3f,.9f,.85f),new Color(.8f,.45f,1),new Color(.55f,1,.38f)};
    private sealed class Piece { public RectTransform rect; public Image image; public Vector2 start, velocity; public float delay,angle,spin,wiggle,size; }
    private readonly List<Piece> pool=new List<Piece>();
    private readonly HashiVictoryTracker tracker=new HashiVictoryTracker();
    private Canvas canvas;
    private HashiGameDisplay gameDisplay;
    private float elapsed=-1f, nextWidth, milestoneWidth, exitWidth;
    private int style;
    private const string StyleKey="Hashi.Confetti.NextStyle";
    private void Awake(){
        canvas=GetComponent<Canvas>();
        gameDisplay=GetComponent<HashiGameDisplay>();
        if(canvas==null || streakText==null || confettiLayer==null || victoryButtons==null || nextButton==null || exitButton==null){Debug.LogError("Hashi: faltan referencias de celebración; ejecuta el instalador.",this);enabled=false;return;}
        nextWidth=((RectTransform)nextButton.transform).sizeDelta.x;
        exitWidth=((RectTransform)exitButton.transform).sizeDelta.x;
        if(milestoneButton!=null) milestoneWidth=((RectTransform)milestoneButton.transform).sizeDelta.x;
        tracker.Observe(HashiGeneratedSession.Current);
        if(sprites==null || sprites.Length==0) Debug.LogWarning("Hashi: asigna sprites al confeti desde el Inspector.",this);
    }
    private void LateUpdate(){
        var p=HashiGeneratedSession.Current;
        if(streakText.gameObject.activeSelf!=(p!=null)) streakText.gameObject.SetActive(p!=null);
        if(exitButton.gameObject.activeSelf!=(p!=null)) exitButton.gameObject.SetActive(p!=null);
        if(p==null){tracker.Observe(null); ClearPieces(); return;}
        streakText.text="Racha: "+p.currentStreak;
        // En vertical el componente de vista coloca la racha bajo la cabecera.
        if(gameDisplay==null || !gameDisplay.HandlesStreakLayout) FitLabel();
        exitButton.interactable=p.solved && nextButton.interactable;
        FitButtons();
        if(tracker.Observe(p)) PlayCelebration();
        Animate();
    }
    private void FitLabel(){
        float scale=Mathf.Max(.001f,canvas.scaleFactor);
        Rect safe=Screen.safeArea;
        float left=safe.xMin/scale, right=(Screen.width-safe.xMax)/scale;
        float top=(Screen.height-safe.yMax)/scale;
        float available=Mathf.Max(1f,Screen.width/scale-left-right);
        float topScale=Mathf.Min(1f,Mathf.Max(.1f,available/1920f));
        RectTransform r=streakText.rectTransform;
        r.anchorMin=r.anchorMax=new Vector2(.5f,1f);
        r.anchoredPosition=new Vector2((left-right)*.5f,-top-55f-50f*topScale-25f);
        r.sizeDelta=new Vector2(Mathf.Min(600f,available*.85f),40f);
    }
    private void FitButtons(){
        int count=1; if(exitButton.gameObject.activeInHierarchy) count++; if(milestoneButton!=null && milestoneButton.gameObject.activeInHierarchy) count++;
        float cap=Mathf.Max(40f,(victoryButtons.rect.width-24f)/count);
        SetWidth(nextButton,nextWidth,cap); SetWidth(exitButton,exitWidth,cap);
        if(milestoneButton!=null) SetWidth(milestoneButton,milestoneWidth,cap);
    }
    private static void SetWidth(LeanButton button,float original,float cap){
        if(button==null) return; var r=button.transform as RectTransform; var size=r.sizeDelta;
        float width=Mathf.Min(original,cap); if(!Mathf.Approximately(size.x,width)){size.x=width;r.sizeDelta=size;}
    }
    public void ExitAfterVictory(){
        var p=HashiGeneratedSession.Current;
        if(p==null || !p.solved || !nextButton.interactable) return;
        SceneManager.LoadScene("GeneratedSelect");
    }
    private void PlayCelebration(){
        if(sprites==null || sprites.Length==0 || duration<=0f) return;
        style=Mathf.Abs(PlayerPrefs.GetInt(StyleKey,0)%3);
        PlayerPrefs.SetInt(StyleKey,(style+1)%3); PlayerPrefs.Save();
        ClearPieces(); elapsed=0f;
        int count=Mathf.Clamp(pieces,8,250);
        for(int i=0;i<count;i++){
            Sprite sprite=sprites[UnityEngine.Random.Range(0,sprites.Length)];
            if(sprite==null) continue;
            var go=new GameObject("Papel",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));
            var r=(RectTransform)go.transform; r.SetParent(confettiLayer,false); r.anchorMin=r.anchorMax=new Vector2(.5f,.5f);
            var image=go.GetComponent<Image>();image.sprite=sprite;image.preserveAspect=true;image.raycastTarget=false;
            image.color=colors!=null && colors.Length>0 ? colors[UnityEngine.Random.Range(0,colors.Length)] : Color.white;
            var part=new Piece{rect=r,image=image,angle=UnityEngine.Random.Range(0f,360f),spin=UnityEngine.Random.Range(-260f,260f),wiggle=UnityEngine.Random.Range(0f,6.28f),size=UnityEngine.Random.Range(.7f,1.25f)*pieceSize};
            if(style==0){ // Explosión central.
                float a=UnityEngine.Random.Range(0f,Mathf.PI*2f), v=UnityEngine.Random.Range(.18f,.52f);
                part.start=new Vector2(0,.08f); part.velocity=new Vector2(Mathf.Cos(a)*v,Mathf.Sin(a)*v+.18f);part.delay=0;
            } else if(style==1){ // Dos cañones laterales.
                float side=i%2==0 ? -1f : 1f;
                part.start=new Vector2(side*.47f,-.43f); part.velocity=new Vector2(-side*UnityEngine.Random.Range(.12f,.40f),UnityEngine.Random.Range(.55f,.9f));part.delay=UnityEngine.Random.Range(0f,.45f);
            } else { // Lluvia de confeti.
                part.start=new Vector2(UnityEngine.Random.Range(-.48f,.48f),.55f); part.velocity=new Vector2(UnityEngine.Random.Range(-.04f,.04f),-UnityEngine.Random.Range(.15f,.32f));part.delay=UnityEngine.Random.Range(0f,1.3f);
            }
            pool.Add(part);
        }
    }
    private void Animate(){
        if(elapsed<0f) return;
        elapsed+=Time.unscaledDeltaTime;
        if(elapsed>=duration){ClearPieces();return;}
        float w=confettiLayer.rect.width,h=confettiLayer.rect.height;
        float factor=Mathf.Clamp(Mathf.Min(w,h)/1080f,.45f,1.5f);
        foreach(var p in pool){
            float t=(elapsed-p.delay)*Mathf.Max(.01f,speed); bool visible=t>=0;
            if(p.image.enabled!=visible) p.image.enabled=visible;
            if(!visible) continue;
            float gravity=style==2 ? .012f : .19f;
            Vector2 v=p.start+p.velocity*t+new Vector2(Mathf.Sin(t*3f+p.wiggle)*.025f*t,-gravity*t*t);
            p.rect.anchoredPosition=new Vector2(v.x*w,v.y*h);
            p.rect.sizeDelta=Vector2.one*p.size*factor;
            p.rect.localRotation=Quaternion.Euler(0,0,p.angle+p.spin*t);
            Color c=p.image.color;c.a=Mathf.Clamp01((duration-elapsed)/.6f);p.image.color=c;
        }
    }
    private void ClearPieces(){foreach(var p in pool) if(p.rect!=null) Destroy(p.rect.gameObject);pool.Clear();elapsed=-1f;}
    private void OnDestroy(){ClearPieces();}
}
