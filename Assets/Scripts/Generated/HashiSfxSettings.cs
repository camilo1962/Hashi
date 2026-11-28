using UnityEngine;

// Recurso compartido por las escenas; los clips y volúmenes son editables en el Inspector.
public sealed class HashiSfxSettings : ScriptableObject
{
    [Header("Sonidos")]
    public AudioClip click, menu, puente, quitarPuente, pistaError, rendirse, victoria;
    [Header("Volúmenes")]
    [Range(0f,1f)] public float volumenGeneral=0.8f;
    [Range(0f,1f)] public float volumenClick=0.65f;
    [Range(0f,1f)] public float volumenMenu=0.65f;
    [Range(0f,1f)] public float volumenPuente=0.75f;
    [Range(0f,1f)] public float volumenQuitar=0.75f;
    [Range(0f,1f)] public float volumenPista=0.8f;
    [Range(0f,1f)] public float volumenRendirse=0.85f;
    [Range(0f,1f)] public float volumenVictoria=0.9f;
}
