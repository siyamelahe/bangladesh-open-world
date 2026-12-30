using UnityEngine;
public class ReflectionQualityToggle : MonoBehaviour
{
    public bool reflectionsEnabled = false;
    [Range(0, 3)] public int reflectionResolution = 1;
    private void Start() => Apply();
    public void SetReflections(bool enabled) { reflectionsEnabled = enabled; Apply(); }
    public void Apply()
    {
        QualitySettings.realtimeReflectionProbes = reflectionsEnabled;
        QualitySettings.reflectionBounces = reflectionsEnabled ? 2 : 1;
        QualitySettings.pixelLightCount = reflectionsEnabled ? 2 : 1;
        Shader.SetGlobalFloat("_VibeReflectionQuality", reflectionResolution);
    }
}
