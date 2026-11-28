using UnityEngine;
using UnityEngine.UI;

public sealed class HashiSurrenderUI : MonoBehaviour
{
    public GameMain game;
    public Button openButton, confirmButton, cancelButton;
    public GameObject panel;
    public Text message;
    private bool ready;
    private void Awake(){
        if(game==null || openButton==null || confirmButton==null || cancelButton==null || panel==null || message==null){
            Debug.LogError("Hashi: faltan referencias del panel de rendición.",this);enabled=false;return;
        }
        openButton.onClick.AddListener(Open);
        confirmButton.onClick.AddListener(Confirm);
        cancelButton.onClick.AddListener(Close);
        panel.SetActive(false); ready=true;
    }
    private void Update(){
        if(!ready) return;
        bool generated=HashiGeneratedSession.Active;
        if(openButton.gameObject.activeSelf!=generated) openButton.gameObject.SetActive(generated);
        openButton.interactable=generated && game.CanSurrender();
    }
    public void Open(){
        if(!game.CanSurrender()) return;
        message.text="¿Rendirse y guardar?\nLa racha volverá a cero. Conservarás el récord y podrás continuar este puzle.";
        panel.SetActive(true);
    }
    public void Close(){panel.SetActive(false);}
    public void Confirm(){
        if(!game.SurrenderAndSave()) message.text="No se ha podido guardar. La rendición no se ha aplicado.";
    }
}
