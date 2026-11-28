using System;
using UnityEngine;
using UnityEngine.UI;

public sealed class HashiRecordsPanel : MonoBehaviour
{
    public Button openButton, closeButton;
    public GameObject panel;
    public Text recordsText;
    private void Awake(){
        if(openButton==null || closeButton==null || panel==null || recordsText==null){Debug.LogError("Hashi: faltan referencias del panel de récords.",this); enabled=false; return;}
        openButton.onClick.AddListener(Open);
        closeButton.onClick.AddListener(Close);
        panel.SetActive(false);
    }
    public void Open(){
        var store=new HashiProgressStore();
        var lines=new System.Text.StringBuilder();
        for(int d=0;d<4;d++){
            if(d>0) lines.Append('\n');
            lines.Append(HashiLevelGenerator.DifficultyNames[d]).Append(": ");
            try{
                var p=store.Load(d);
                if(p==null) lines.Append("récord 0  ·  racha 0");
                else lines.Append("récord ").Append(p.bestStreak).Append("  ·  racha ").Append(p.currentStreak);
            }catch(Exception e){Debug.LogException(e);lines.Append("no disponible");}
        }
        recordsText.text=lines.ToString();
        panel.SetActive(true);
    }
    public void Close(){panel.SetActive(false);}
}
