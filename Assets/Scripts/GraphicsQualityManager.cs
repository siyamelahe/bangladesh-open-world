using UnityEngine;
public class GraphicsQualityManager : MonoBehaviour
{
    public enum Profile { Low, Medium, High }
    public Profile startupProfile = Profile.Low;
    public bool applyOnStart = true;
    private void Start() { if (applyOnStart) Apply(startupProfile); }
    public void Apply(Profile profile)
    {
        switch (profile)
        {
            case Profile.Low:
                QualitySettings.SetQualityLevel(0, true); QualitySettings.antiAliasing = 0; QualitySettings.shadowDistance = 15f; QualitySettings.vSyncCount = 0; Application.targetFrameRate = 30; break;
            case Profile.Medium:
                QualitySettings.SetQualityLevel(Mathf.Min(1, QualitySettings.names.Length - 1), true); QualitySettings.antiAliasing = 2; QualitySettings.shadowDistance = 35f; QualitySettings.vSyncCount = 0; Application.targetFrameRate = 45; break;
            case Profile.High:
                QualitySettings.SetQualityLevel(Mathf.Max(0, QualitySettings.names.Length - 1), true); QualitySettings.antiAliasing = 4; QualitySettings.shadowDistance = 60f; QualitySettings.vSyncCount = 1; Application.targetFrameRate = 60; break;
        }
    }
}
