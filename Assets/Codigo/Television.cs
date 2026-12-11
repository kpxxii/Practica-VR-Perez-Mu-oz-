using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(MeshRenderer), typeof(AudioSource))]
public sealed class Television : MonoBehaviour
{
    [SerializeField] private Material pantallaEncendida;

    private MeshRenderer pantalla;
    private Material pantallaApagada;
    private AudioSource audioTelevision;
    private bool encendida;

    private void Awake()
    {
        pantalla = GetComponent<MeshRenderer>();
        pantallaApagada = pantalla.sharedMaterial;
        audioTelevision = GetComponent<AudioSource>();
    }

    public void Alternar()
    {
        encendida = !encendida;
        pantalla.sharedMaterial = encendida ? pantallaEncendida : pantallaApagada;

        if (encendida)
            audioTelevision.Play();
        else
            audioTelevision.Stop();
    }
}
