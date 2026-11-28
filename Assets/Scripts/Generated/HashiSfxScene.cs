using UnityEngine;
using UnityEngine.UI;
using Lean.Gui;

[DefaultExecutionOrder(-1000)]
public sealed class HashiSfxScene : MonoBehaviour
{
    public HashiSfxSettings settings;
    private void Awake(){
        if(settings==null){Debug.LogError("Hashi: falta el recurso de sonidos de efectos.",this);return;}
        HashiSfx.Configure(settings);
    }
    private void Start(){
        if(settings==null)return;
        var selector=GetComponent<HashiGeneratedMenu>();
        var surrender=GetComponent<HashiSurrenderUI>();
        foreach(var b in GetComponentsInChildren<Button>(true)){
            if(b.GetComponent<HashiSfxToggle>()!=null)continue;
            // La confirmación solo suena cuando realmente se guarda la rendición.
            if(surrender!=null && b==surrender.confirmButton)continue;
            bool difficulty=false;
            if(selector!=null && selector.difficultyButtons!=null)
                foreach(var d in selector.difficultyButtons) if(b==d){difficulty=true;break;}
            if(difficulty)b.onClick.AddListener(HashiSfx.PlayMenu);
            else b.onClick.AddListener(HashiSfx.PlayClick);
        }
        foreach(var b in GetComponentsInChildren<LeanButton>(true)) b.OnClick.AddListener(HashiSfx.PlayClick);
    }
}
