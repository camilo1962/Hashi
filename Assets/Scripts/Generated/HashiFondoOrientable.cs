using UnityEngine;
using UnityEngine.UI;

// Añadir a la Image de fondo de cada escena. Los sprites se asignan en el Inspector.
[RequireComponent(typeof(Image), typeof(AspectRatioFitter))]
public sealed class HashiFondoOrientable : MonoBehaviour
{
    [Tooltip("Cielo para una pantalla más ancha que alta.")]
    public Sprite horizontal;
    [Tooltip("Cielo para una pantalla más alta que ancha.")]
    public Sprite vertical;

    private Image image;
    private AspectRatioFitter fitter;
    private Sprite lastSprite;
    private bool warned;

    private void Awake()
    {
        image = GetComponent<Image>();
        fitter = GetComponent<AspectRatioFitter>();
        // Este objeto es solo decorativo: no debe impedir tocar los botones.
        image.raycastTarget = false;
        image.type = Image.Type.Simple;
        image.preserveAspect = false; // El AspectRatioFitter mantiene la proporción.
        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
    }

    private void OnEnable()
    {
        lastSprite = null;
        Refresh();
    }

    private void LateUpdate()
    {
        // Screen se actualiza cuando el dispositivo o la Game View han girado.
        Refresh();
    }

    private void Refresh()
    {
        if (image == null || fitter == null || Screen.width <= 0 || Screen.height <= 0) return;
        bool portrait = Screen.height > Screen.width;
        Sprite target = portrait ? vertical : horizontal;
        if (target == null)
        {
            if (!warned)
            {
                Debug.LogWarning("Hashi: falta asignar un sprite horizontal o vertical en HashiFondoOrientable.", this);
                warned = true;
            }
            target = portrait ? horizontal : vertical; // Si falta uno, no dejar la pantalla vacía.
        }
        if (target == null) return;
        if (target != lastSprite || image.sprite != target)
        {
            image.sprite = target;
            Rect rect = target.rect;
            if (rect.width > 0f && rect.height > 0f) fitter.aspectRatio = rect.width / rect.height;
            lastSprite = target;
        }
    }
}
