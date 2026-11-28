using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MuteButton : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private Sprite[] sprites;


    // Cada escena refleja el estado guardado, incluso al volver a activar el botón.
    private void OnEnable() {
        Refresh(SoundController.Instance.isMuted);
    }

    private void Start() {
        Refresh(SoundController.Instance.isMuted);
    }

    public void Refresh(bool isMuted) {
        int index = isMuted ? 0 : 1;
        if (image != null && sprites != null && index < sprites.Length)
            image.sprite = sprites[index];
    }
}
