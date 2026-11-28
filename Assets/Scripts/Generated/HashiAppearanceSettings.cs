using UnityEngine;

// Catálogo compartido y editable desde el Inspector.
public sealed class HashiAppearanceSettings : ScriptableObject
{
    [Tooltip("Añade o elimina sprites aquí; usa nombres distintos para conservar la selección al cambiar el orden.")]
    public Sprite[] nodeSprites;
    [Tooltip("El rojo intenso se reserva para marcar los errores de pistas.")]
    public Color[] bridgeColors={Color.white,new Color(.35f,.9f,1f),new Color(1f,.88f,.2f),new Color(.85f,.55f,1f),new Color(1f,.7f,.32f),new Color(.45f,1f,.65f)};
    [Tooltip("Grosor de cada línea en unidades del tablero (1 a 10).")]
    public float[] bridgeWidths={2f,4f,6f};
}
