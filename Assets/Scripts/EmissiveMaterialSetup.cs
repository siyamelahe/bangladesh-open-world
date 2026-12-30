using UnityEngine;
[RequireComponent(typeof(Renderer))]
public class EmissiveMaterialSetup : MonoBehaviour
{
    public Color emissionColor = new Color(1f, 0.1f, 0.45f, 1f);
    [Min(0f)] public float intensity = 2f;
    public bool enableEmission = true;
    private void Start()
    {
        Renderer renderer = GetComponentRenderer(); Material material = renderer.material;
        if (!material.HasProperty("_EmissionColor")) return;
        if (enableEmission) material.EnableKeyword("_EMISSION"); else material.DisableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", emissionColor * intensity);
    }
}
