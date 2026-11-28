using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Lean.Gui;
using System;
using System.Threading.Tasks;

public class GameMain : MonoBehaviour
{
    [SerializeField] private RectTransform gamePanelRect;
    [SerializeField] private Text statusText;
    [SerializeField] private GameObject cgObject, levelButtons;
    [SerializeField] private CGController cgController;
    [SerializeField] private LeanButton nextButton;
    // Asignados por Tools > Hashi > Instalar boton de pistas.
    public Button hintButton;
    public Text hintButtonText;
    public Text hintMessage;
    [Header("Opción tras el nivel 50 (asignada por el instalador)")]
    public LeanButton milestoneDifficultyButton;

    public const int PLAYING = 1, OVER = 0;
    private int status = OVER;

    public BlockManager blockManager;
    public BridgeManager bridgeManager;

    void Start()
    {
        generatedStore = new HashiProgressStore();
        // blockManager.CreateBlocks(MapData.TEST_MAP);
        if (HashiGeneratedSession.Active) {
            EnableGeneratedRotation();
            ApplyGeneratedLayout();
            LoadGenerated();
        }
        else { if(hintButton!=null) hintButton.gameObject.SetActive(false); if(milestoneDifficultyButton!=null) milestoneDifficultyButton.gameObject.SetActive(false); Restart(); }
    }

    private HashiProgress Generated { get { return HashiGeneratedSession.Current; } }
    private HashiProgressStore generatedStore;
    private bool generatingNext;
    private bool hintWorking;
    private bool displayPortrait;
    private bool rotationEnabled;
    private int layoutWidth, layoutHeight;
    private Rect layoutSafeArea;
    private float layoutScale;

    // Ajustes de la vista en unidades del Canvas. No modifican el prefab Top.
    [Header("Orientación del tablero automático")]
    [SerializeField] private float topMargin = 165f;
    [SerializeField] private float bottomMargin = 150f;
    [SerializeField] private float sideMargin = 30f;
    [SerializeField] private float maxBoardScale = 3f;

    private void EnableGeneratedRotation(){
        rotationEnabled=true;
#if UNITY_ANDROID && !UNITY_EDITOR
        Screen.autorotateToPortrait=true;
        Screen.autorotateToPortraitUpsideDown=false;
        Screen.autorotateToLandscapeLeft=true;
        Screen.autorotateToLandscapeRight=true;
        Screen.orientation=ScreenOrientation.AutoRotation;
#endif
    }
    private void OnDestroy(){
#if UNITY_ANDROID && !UNITY_EDITOR
        if(rotationEnabled){
            // Los menús originales todavía están diseñados para horizontal.
            Screen.autorotateToPortrait=false;
            Screen.autorotateToPortraitUpsideDown=false;
            Screen.autorotateToLandscapeLeft=true;
            Screen.autorotateToLandscapeRight=true;
            Screen.orientation=ScreenOrientation.AutoRotation;
        }
#endif
    }
    private void Update(){
        if(!rotationEnabled || !HashiGeneratedSession.Active || hintWorking || generatingNext) return;
        Rect safe=Screen.safeArea;
        var canvas=gamePanelRect.GetComponentInParent<Canvas>();
        float scale=canvas!=null ? canvas.scaleFactor : 0f;
        if(layoutWidth!=Screen.width || layoutHeight!=Screen.height || layoutSafeArea!=safe || !Mathf.Approximately(layoutScale,scale)){
            bool wasPortrait=displayPortrait;
            ApplyGeneratedLayout();
            if(wasPortrait!=displayPortrait) LoadGenerated();
            else FitGeneratedBoard();
        }
    }
    private void ApplyGeneratedLayout(){
        if(Screen.width<=0 || Screen.height<=0) return;
        layoutWidth=Screen.width; layoutHeight=Screen.height; layoutSafeArea=Screen.safeArea;
        displayPortrait=Screen.height>Screen.width;
        var canvas=gamePanelRect.GetComponentInParent<Canvas>();
        if(canvas==null || canvas.scaleFactor<=0) return;
        float f=canvas.scaleFactor; layoutScale=f;
        float left=layoutSafeArea.xMin/f, right=(Screen.width-layoutSafeArea.xMax)/f;
        float bottom=layoutSafeArea.yMin/f, top=(Screen.height-layoutSafeArea.yMax)/f;
        var area=gamePanelRect.parent as RectTransform;
        if(area!=null){
            area.anchorMin=Vector2.zero; area.anchorMax=Vector2.one;
            area.offsetMin=new Vector2(left+sideMargin,bottom+bottomMargin);
            area.offsetMax=new Vector2(-right-sideMargin,-top-topMargin);
        }
        var topRect=statusText!=null ? statusText.transform.parent as RectTransform : null;
        if(topRect!=null){
            topRect.anchorMin=topRect.anchorMax=new Vector2(.5f,1f);
            topRect.anchoredPosition=new Vector2((left-right)*.5f,-top-55f);
            float available=(Screen.width/f)-left-right;
            float topScale=Mathf.Min(1f,Mathf.Max(.1f,available/1920f));
            topRect.localScale=new Vector3(topScale,topScale,1f);
        }
        Canvas.ForceUpdateCanvases();
        var buttons=levelButtons!=null ? levelButtons.transform as RectTransform : null;
        if(buttons!=null){
            buttons.anchorMin=buttons.anchorMax=new Vector2(.5f,0f);
            buttons.anchoredPosition=new Vector2(0f,-70f);
            buttons.sizeDelta=new Vector2(area!=null ? Mathf.Max(1f,area.rect.width) : 1900f,100f);
        }
        if(hintMessage!=null){
            var r=hintMessage.rectTransform;
            r.anchorMin=r.anchorMax=Vector2.zero;
            r.anchoredPosition=new Vector2(left+40f,bottom+25f);
            r.sizeDelta=new Vector2(Mathf.Max(1f,Screen.width/f-left-right-80f),75f);
        }
        Canvas.ForceUpdateCanvases();
    }
    private void FitGeneratedBoard(){
        var area=gamePanelRect.parent as RectTransform;
        Vector2 size=gamePanelRect.sizeDelta;
        if(area==null || size.x<=0 || size.y<=0) return;
        float scale=Mathf.Min(maxBoardScale,Mathf.Min(Mathf.Max(1f,area.rect.width)/size.x,Mathf.Max(1f,area.rect.height)/size.y));
        gamePanelRect.localScale=new Vector3(scale,scale,1f);
    }
    private List<HashiSavedBridge> CanonicalSnapshot(){
        return HashiOrientation.ConvertBridges(bridgeManager.SnapshotGenerated(),displayPortrait);
    }
    private void ShowGeneratedHintError(){
        bridgeManager.ShowHintError(HashiOrientation.DisplayHint(Generated,displayPortrait));
    }

    private void LoadGenerated(){
        blockManager.Clear();
        bridgeManager.Clear();
        var mapData=HashiOrientation.DisplayMap(HashiProgressStore.ToMapData(Generated),displayPortrait);
        gamePanelRect.sizeDelta=Utils.GetGamePanelSize(mapData.Width(),mapData.Height());
        FitGeneratedBoard();
        blockManager.InitMap(mapData);
        blockManager.CreateAllBlocks(mapData);
        foreach(var saved in Generated.bridges){
            var edge=HashiOrientation.ConvertBridge(saved,displayPortrait);
            var a=blockManager.GetAt(edge.x1,edge.y1);
            var b=blockManager.GetAt(edge.x2,edge.y2);
            for(int i=0;i<edge.count;i++) bridgeManager.TryCreateBridge(a,b);
        }
        status=Generated.solved ? OVER : PLAYING;
        statusText.text=Generated.solved ? "¡Nivel completado!" : mapData.name;
        cgObject.SetActive(false);
        levelButtons.SetActive(Generated.solved);
        nextButton.interactable=Generated.solved;
        RefreshMilestoneUI();
        ShowGeneratedHintError();
        if(hintMessage!=null) hintMessage.text=Generated.hasHintError ? "Corrige el puente rojo." :
            (Generated.solved && HashiProgressStore.IsMilestone(Generated) ? "Puedes continuar o cambiar de dificultad." : "");
        RefreshHintUI();
    }

    private void SaveGeneratedState(){
        // Una única copia transaccional incluye puentes, resolución y racha.
        var updated=JsonUtility.FromJson<HashiProgress>(JsonUtility.ToJson(Generated));
        updated.bridges=CanonicalSnapshot();
        if(updated.hasHintError){
            bool present=false;
            foreach(var b in updated.bridges)
                if(HashiProgressStore.SamePair(b.x1,b.y1,b.x2,b.y2,updated.hintX1,updated.hintY1,updated.hintX2,updated.hintY2) && b.count==updated.hintCount)
                    { present=true; break; }
            if(!present) updated.hasHintError=false;
        }
        updated.solved=false;
        if(blockManager.CheckWin()){
            updated.solved=true;
            try { HashiProgressStore.Validate(updated,updated.difficulty); }
            catch(System.IO.InvalidDataException) { updated.solved=false; }
        }
        try {
            if(updated.solved) HashiProgressStore.CountSolvedOnce(updated);
            generatedStore.Save(updated);
        } catch(Exception e){ Debug.LogException(e); LoadGenerated(); statusText.text="No se guardó el cambio. Revisa la consola."; return; }
        HashiSfx.PlayBridgeChange(Generated.bridges,updated.bridges,updated.solved);
        HashiGeneratedSession.Current=updated;
        ShowGeneratedHintError();
        if(hintMessage!=null && !updated.hasHintError) hintMessage.text="";
        if(updated.solved) Win();
    }

    public bool CanSurrender(){
        return HashiGeneratedSession.Active && status==PLAYING && !hintWorking && !generatingNext;
    }
    // La rendición conserva el puzle y termina la racha, sin alterar el récord.
    public bool SurrenderAndSave(){
        if(!CanSurrender()) return false;
        var updated=JsonUtility.FromJson<HashiProgress>(JsonUtility.ToJson(Generated));
        updated.currentStreak=0;
        try { generatedStore.Save(updated); }
        catch(Exception e){ Debug.LogException(e); return false; }
        HashiGeneratedSession.Current=updated;
        HashiSfx.Play(HashiSfxKind.Rendirse);
        SceneManager.LoadScene("GeneratedSelect");
        return true;
    }

    private sealed class HintSearch
    {
        public HashiSolutionCounter.Outcome outcome;
        public List<HashiLevelGenerator.SolutionBridge> solution;
    }

    private void RefreshHintUI(){
        if(hintButton==null) return;
        hintButton.gameObject.SetActive(HashiGeneratedSession.Active);
        if(!HashiGeneratedSession.Active) return;
        if(hintButtonText!=null) hintButtonText.text=Generated.hintsRemaining.ToString();
        hintButton.interactable=!hintWorking && !generatingNext && status==PLAYING && Generated.hintsRemaining>0;
    }

    public void UseHint(){
        if(!HashiGeneratedSession.Active || status!=PLAYING || hintWorking || generatingNext || Generated.hintsRemaining<=0) return;
        if(Generated.hasHintError){
            if(hintMessage!=null) hintMessage.text="Corrige el puente rojo antes de pedir otra pista.";
            return;
        }
        StartCoroutine(FindHint());
    }

    private IEnumerator FindHint(){
        hintWorking=true; RefreshHintUI();
        if(hintMessage!=null) hintMessage.text="Buscando pista…";
        MapData map=null; Exception readFailure=null;
        try { map=HashiProgressStore.ToMapData(Generated); }
        catch(Exception e) { readFailure=e; }
        if(readFailure!=null){
            Debug.LogException(readFailure); hintWorking=false; RefreshHintUI();
            if(hintMessage!=null) hintMessage.text="No se pudo leer el tablero."; yield break;
        }
        Task<HintSearch> task=Task.Run(() => {
            List<HashiLevelGenerator.SolutionBridge> solution;
            var outcome=HashiSolutionCounter.FindUnique(map,out solution,100000);
            return new HintSearch { outcome=outcome,solution=solution };
        });
        while(!task.IsCompleted) yield return null;
        if(task.IsCanceled || task.IsFaulted || task.Result.outcome!=HashiSolutionCounter.Outcome.Unique){
            if(task.Exception!=null) Debug.LogException(task.Exception);
            hintWorking=false; RefreshHintUI();
            if(hintMessage!=null) hintMessage.text="No se pudo verificar una pista. No se ha descontado."; yield break;
        }
        var solutionEdges=task.Result.solution;
        var current=CanonicalSnapshot();
        HashiSavedBridge incorrect=null;
        foreach(var b in current){
            int expected=0;
            foreach(var e in solutionEdges)
                if(HashiProgressStore.SamePair(b.x1,b.y1,b.x2,b.y2,e.x1,e.y1,e.x2,e.y2)) { expected=e.count; break; }
            if(b.count>expected){ incorrect=b; break; }
        }
        var updated=JsonUtility.FromJson<HashiProgress>(JsonUtility.ToJson(Generated));
        string message;
        if(incorrect!=null){
            updated.hasHintError=true;
            updated.hintX1=incorrect.x1; updated.hintY1=incorrect.y1;
            updated.hintX2=incorrect.x2; updated.hintY2=incorrect.y2; updated.hintCount=incorrect.count;
            message="Corrige el puente rojo.";
        }else{
            HashiLevelGenerator.SolutionBridge missing=null; HashiSavedBridge existing=null;
            foreach(var e in solutionEdges){
                HashiSavedBridge b=null;
                foreach(var candidate in updated.bridges)
                    if(HashiProgressStore.SamePair(candidate.x1,candidate.y1,candidate.x2,candidate.y2,e.x1,e.y1,e.x2,e.y2)) { b=candidate; break; }
                if((b==null ? 0 : b.count)<e.count){ missing=e; existing=b; break; }
            }
            if(missing==null){
                hintWorking=false; RefreshHintUI();
                if(hintMessage!=null) hintMessage.text="No queda ningún puente que añadir."; yield break;
            }
            if(existing==null) updated.bridges.Add(new HashiSavedBridge(missing.x1,missing.y1,missing.x2,missing.y2,1));
            else existing.count++;
            // Marcar victoria solo si además se cumplen todas las reglas y la conectividad.
            updated.solved=true;
            try { HashiProgressStore.Validate(updated,updated.difficulty); }
            catch(System.IO.InvalidDataException) { updated.solved=false; }
            message="Se ha añadido un puente correcto.";
        }
        updated.hintsRemaining--;
        Exception saveFailure=null;
        try { if(updated.solved) HashiProgressStore.CountSolvedOnce(updated); generatedStore.Save(updated); }
        catch(Exception e) { saveFailure=e; }
        if(saveFailure!=null){
            Debug.LogException(saveFailure); hintWorking=false; RefreshHintUI();
            if(hintMessage!=null) hintMessage.text="No se pudo guardar la pista; no se ha aplicado."; yield break;
        }
        HashiGeneratedSession.Current=updated;
        if(updated.solved) HashiSfx.Play(HashiSfxKind.Victoria);
        else if(incorrect!=null) HashiSfx.Play(HashiSfxKind.PistaError);
        else HashiSfx.Play(HashiSfxKind.Puente);
        hintWorking=false;
        LoadGenerated();
        if(hintMessage!=null) hintMessage.text=updated.solved && HashiProgressStore.IsMilestone(updated) ? "Puedes continuar o cambiar de dificultad." : message;
    }

    private void RefreshMilestoneUI(){
        if(milestoneDifficultyButton!=null){
            milestoneDifficultyButton.gameObject.SetActive(HashiGeneratedSession.Active && Generated.solved && HashiProgressStore.IsMilestone(Generated));
            milestoneDifficultyButton.interactable=!generatingNext;
        }
    }
    public void ChooseGeneratedDifficulty(){
        if(!HashiGeneratedSession.Active || !Generated.solved || !HashiProgressStore.IsMilestone(Generated) || generatingNext || hintWorking) return;
        SceneManager.LoadScene("GeneratedSelect");
    }

    private IEnumerator GenerateNext(){
        generatingNext=true;
        statusText.text="Generando siguiente nivel…";
        nextButton.interactable=false; RefreshMilestoneUI();
        if(Generated.levelIndex==int.MaxValue){
            statusText.text="Límite de numeración alcanzado."; generatingNext=false; nextButton.interactable=false; RefreshMilestoneUI(); yield break;
        }
        int d=Generated.difficulty, next=Generated.levelIndex+1, stage=Generated.minimumSizeStage;
        var history=new List<string>(Generated.puzzleKeys);
        var used=new HashSet<string>(history);
        int seed=Guid.NewGuid().GetHashCode();
        Task<HashiLevelGenerator.Result> task=Task.Run(() => HashiLevelGenerator.GenerateUnique(d,next,seed,500,100000,stage,used));
        while(!task.IsCompleted) yield return null;
        if(task.IsFaulted || task.IsCanceled){
            if(task.Exception!=null) Debug.LogException(task.Exception);
            statusText.text="No se pudo generar. Inténtalo de nuevo.";
            nextButton.interactable=true; generatingNext=false; RefreshMilestoneUI(); yield break;
        }
        HashiProgress nextProgress=null; Exception failure=null;
        try{
            nextProgress=HashiProgressStore.MakeProgress(d,next,task.Result.map,history);
            nextProgress.currentStreak=Generated.currentStreak;
            nextProgress.bestStreak=Generated.bestStreak;
            generatedStore.Save(nextProgress);
        }catch(Exception e){ failure=e; }
        if(failure!=null){
            Debug.LogException(failure); statusText.text="Error al guardar el nivel.";
            nextButton.interactable=true; generatingNext=false; RefreshMilestoneUI(); yield break;
        }
        HashiGeneratedSession.Current=nextProgress;
        generatingNext=false;
        LoadGenerated();
    }

    public void Restart(){
        if(HashiGeneratedSession.Active){
            if(generatingNext || hintWorking) return;
            var reset=JsonUtility.FromJson<HashiProgress>(JsonUtility.ToJson(Generated));
            reset.bridges.Clear(); reset.solved=false; reset.hasHintError=false;
            try{ generatedStore.Save(reset); }
            catch(Exception e){ Debug.LogException(e); statusText.text="No se pudo reiniciar."; return; }
            HashiGeneratedSession.Current=reset;
            LoadGenerated(); return;
        }
        blockManager.Clear();
        bridgeManager.Clear();
        // blockManager.CreateBlocks(MapData.TEST_MAP);
        // blockManager.CreateBlocks(MapDataController.Instance.GetMapAtIndex("Test", 0));

        var mapData = MapDataController.Instance.GetMapData();
        // Debug.Log("width" + mapData.width);
        gamePanelRect.sizeDelta = Utils.GetGamePanelSize(mapData.Width(), mapData.Height());
        blockManager.InitMap(mapData);
        blockManager.CreateAllBlocks(mapData);


        statusText.text = mapData.name;
        status = PLAYING;

        cgObject.SetActive(false);
        levelButtons.SetActive(false);
        // cgController.SetCGList();
    }

    public void NextLevel(){
        if(HashiGeneratedSession.Active){
            if(!generatingNext && !hintWorking && Generated.solved) StartCoroutine(GenerateNext());
            return;
        }
        MapDataController.Instance.SetNextMap();
        Restart();
    }

    public void Win(){
        if(HashiGeneratedSession.Active){
            status=OVER;
            statusText.text="¡Nivel completado!";
            levelButtons.SetActive(true);
            nextButton.interactable=true;
            RefreshMilestoneUI();
            if(hintMessage!=null && HashiProgressStore.IsMilestone(Generated)) hintMessage.text="Puedes continuar o cambiar de dificultad.";
            RefreshHintUI();
            return;
        }

        statusText.text = "Level Clear!";

        
        status = OVER;

        // 显示CG
        // int currentLevel = MapDataController.Instance.CurrentLevel();
        // int currentIndex = MapDataController.Instance.CurrentIndex();
        // cgObject.SetActive(true);
        // var cg = SaveController.Instance.GetCG(currentLevel, currentIndex-1);
        // cgController.SetCG(cg);

        levelButtons.SetActive(true);
        nextButton.interactable = MapDataController.Instance.HasNext();

        // 存储过关信息
        Debug.Log("Level clear");
        SaveController.Instance.CompleteLevel(MapDataController.Instance.CurrentLevel(), MapDataController.Instance.CurrentIndex());
        SaveController.Instance.Save();
    }

    // public void Quit(){
    //     Application.Quit();
    // }

    public void ClickBlock(Block b){
        if(HashiGeneratedSession.Active && (status != PLAYING || hintWorking)) return;
        blockManager.MarkBlock(b);
    }

    public void TryCreateBridge(Block a, int dir){

        if(HashiGeneratedSession.Active && (status != PLAYING || hintWorking)) return;
        Block b = blockManager.FindBlock(a, dir);
        if(b!=null){
            if(HashiGeneratedSession.Active){ bridgeManager.CycleGenerated(a,b); SaveGeneratedState(); return; }
            bridgeManager.TryCreateBridge(a,b);

            // Debug.Log("Check win");
            if(blockManager.CheckWin()){
                Win();
            }
        }
    }

    public void ClickBridge(Bridge bridge, int type){
        if(HashiGeneratedSession.Active){
            if(status != PLAYING || hintWorking) return;
            bridgeManager.CycleGenerated(bridge); SaveGeneratedState(); return;
        }
        bridgeManager.ClickBridge(bridge, type);

        if(blockManager.CheckWin()){
            Win();
        }
    }

    public void TryCreateBridgeToRight(Block b){
        TryCreateBridge(b, Utils.RIGHT);
    }

    public void TryCreateBridgeToLeft(Block b){
        TryCreateBridge(b, Utils.LEFT);
    }

    public void TryCreateBridgeToUp(Block b){
        TryCreateBridge(b, Utils.UP);
    }

    public void TryCreateBridgeToDown(Block b){
        TryCreateBridge(b, Utils.DOWN);
    }


    public void LoadScene(string name){
        SceneManager.LoadScene(name);
    }

    
}
