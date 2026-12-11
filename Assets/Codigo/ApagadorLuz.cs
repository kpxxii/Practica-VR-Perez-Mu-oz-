using UnityEngine;

[DisallowMultipleComponent]
public sealed class ApagadorLuz : MonoBehaviour
{
    // El segundo material del prefab de lámpara corresponde a la bombilla.
    private const int RanuraBombilla = 1;
    private static readonly int Emision = Shader.PropertyToID("_EmissionColor");

    [SerializeField] private Light luz;
    [SerializeField] private Transform lampara;

    private Renderer bombilla;
    private MaterialPropertyBlock propiedades;
    private Color colorEncendida;

    private void Awake()
    {
        if (!luz || !lampara)
            return;

        bombilla = lampara.GetComponentInChildren<Renderer>();
        if (!bombilla)
            return;

        Material[] materiales = bombilla.sharedMaterials;
        if (materiales.Length <= RanuraBombilla || !materiales[RanuraBombilla] ||
            !materiales[RanuraBombilla].HasProperty(Emision))
            return;

        colorEncendida = materiales[RanuraBombilla].GetColor(Emision);
        propiedades = new MaterialPropertyBlock();
        ActualizarBrillo();
    }

    public void Alternar()
    {
        if (!luz)
            return;

        luz.enabled = !luz.enabled;
        ActualizarBrillo();
    }

    private void ActualizarBrillo()
    {
        if (!bombilla || propiedades == null)
            return;

        bombilla.GetPropertyBlock(propiedades, RanuraBombilla);
        propiedades.SetColor(Emision, luz.enabled ? colorEncendida : Color.black);
        bombilla.SetPropertyBlock(propiedades, RanuraBombilla);
    }
}
