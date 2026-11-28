using System;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Interfaz editable: el instalador de Editor crea la escena y asigna estos campos.
public class HashiGeneratedMenu : MonoBehaviour
{
    public Button[] difficultyButtons;
    public Button continueButton, newButton, backButton, legacyButton, confirmButton, cancelButton;
    public Text titleText, infoText, messageText, continueText;
    public GameObject confirmationPanel;
    private HashiProgressStore store;
    private int selected;
    private HashiProgress loaded;
    private bool busy, loadError;

    private void Awake()
    {
        store = new HashiProgressStore();
        HashiGeneratedSession.Exit();
        for(int i=0;i<difficultyButtons.Length;i++) { int choice=i; difficultyButtons[i].onClick.AddListener(() => Select(choice)); }
        continueButton.onClick.AddListener(Continue);
        newButton.onClick.AddListener(NewClicked);
        backButton.onClick.AddListener(() => SceneManager.LoadScene("MainMenu"));
        legacyButton.onClick.AddListener(() => { HashiGeneratedSession.Exit(); SceneManager.LoadScene("LevelSelect"); });
        confirmButton.onClick.AddListener(() => { confirmationPanel.SetActive(false); StartCoroutine(CreateNew()); });
        cancelButton.onClick.AddListener(() => confirmationPanel.SetActive(false));
        var question=confirmationPanel.transform.Find("Pregunta");
        if(question!=null){
            var text=question.GetComponent<Text>();
            if(text!=null) text.text="¿Empezar de nuevo esta dificultad?\nSe reiniciarán el progreso, la racha y el historial. El récord se conserva.";
        }
        confirmationPanel.SetActive(false);
        Select(0);
    }
    private void Select(int difficulty)
    {
        if(busy) return;
        selected=difficulty; loaded=null; loadError=false; messageText.text="";
        titleText.text="Dificultad: " + HashiLevelGenerator.DifficultyNames[selected];
        try { loaded=store.Load(selected); }
        catch(Exception e) { loadError=true; Debug.LogException(e); messageText.text="No se pudo leer la partida. Revisa la consola; no se ha borrado."; }
        if(loaded==null) infoText.text=loadError ? "Guardado no disponible" : "Sin partida guardada";
        else {
            string state=loaded.solved ? " · nivel completado" : " · en curso";
            string number=(loaded.levelIndex+1L).ToString();
            if(loaded.levelIndex<HashiLevelGenerator.LevelCount(selected)) number+="/"+HashiLevelGenerator.LevelCount(selected);
            infoText.text="Nivel " + number + " · " + loaded.map.width + " × " + loaded.map.height + state;
        }
        continueText.text=loaded==null ? "Comenzar" : "Continuar";
        RefreshButtons();
    }
    private void RefreshButtons()
    {
        foreach(var button in difficultyButtons) button.interactable=!busy;
        continueButton.interactable=!busy && !loadError;
        newButton.interactable=!busy && !loadError;
        backButton.interactable=!busy;
        legacyButton.interactable=!busy;
        var records=GetComponent<HashiRecordsPanel>();
        if(records!=null && records.openButton!=null) records.openButton.interactable=!busy;
    }
    private void Continue()
    {
        if(busy || loadError) return;
        if(loaded==null) StartCoroutine(CreateNew());
        else { HashiGeneratedSession.Current=loaded; SceneManager.LoadScene("Game"); }
    }
    private void NewClicked()
    {
        if(busy || loadError) return;
        if(loaded==null) StartCoroutine(CreateNew());
        else confirmationPanel.SetActive(true);
    }
    private IEnumerator CreateNew()
    {
        busy=true; RefreshButtons(); messageText.text="Generando nivel…";
        int difficulty=selected, seed=Guid.NewGuid().GetHashCode();
        Task<HashiLevelGenerator.Result> task=Task.Run(() => HashiLevelGenerator.GenerateUnique(difficulty,0,seed,500,100000));
        while(!task.IsCompleted) yield return null;
        if(task.IsFaulted || task.IsCanceled){
            if(task.Exception!=null) Debug.LogException(task.Exception);
            messageText.text="No se pudo generar el nivel. Inténtalo de nuevo.";
            busy=false; RefreshButtons(); yield break;
        }
        HashiProgress progress=null; Exception failure=null;
        try { progress=HashiProgressStore.MakeProgress(difficulty,0,task.Result.map); if(loaded!=null) progress.bestStreak=loaded.bestStreak; store.Save(progress); }
        catch(Exception e) { failure=e; }
        if(failure!=null){
            Debug.LogException(failure); messageText.text="No se pudo guardar la partida. Revisa la consola.";
            busy=false; RefreshButtons(); yield break;
        }
        HashiGeneratedSession.Current=progress;
        SceneManager.LoadScene("Game");
    }
}
