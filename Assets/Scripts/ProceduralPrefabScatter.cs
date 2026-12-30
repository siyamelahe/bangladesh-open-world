using UnityEngine;
public class ProceduralPrefabScatter : MonoBehaviour
{
    public GameObject[] prefabs;
    public int instanceCount = 100;
    public Vector2 areaSize = new Vector2(100f, 100f);
    public int seed = 12345;
    public bool randomYaw = true;
    public Vector2 uniformScaleRange = new Vector2(0.85f, 1.2f);
    [ContextMenu("Generate Instances")]
    public void Generate()
    {
        if (prefabs == null || prefabs.Length == 0) { Debug.LogWarning("Assign at least one prefab before generating.", this); return; }
        var random = new System.Random(seed);
        for (int i = transform.childCount - 1; i >= 0; i--) { Transform child = transform.GetChild(i); if (Application.isPlaying) Destroy(child.gameObject); else DestroyImmediate(child.gameObject); }
        for (int i = 0; i Mathf.Max(0, instanceCount); i++)
        {
            GameObject prefab = prefabs[random.Next(prefabs.Length)]; if (prefab == null) continue;
            float x = ((float)random.NextDouble() - 0.5f) * areaSize.x; float z = ((float)random.NextDouble() - 0.5f) * areaSize.y;
            float yaw = randomYaw ? (float)random.NextDouble() * 360f : 0f; float scale = Mathf.Lerp(uniformScaleRange.x, uniformScaleRange.y, (float)random.NextDouble());
            GameObject instance = Instantiate(prefab, transform); instance.name = prefab.name + "_" + i.ToString("000"); instance.transform.localPosition = new Vector3(x, 0f, z); instance.transform.localRotation = Quaternion.Euler(0f, yaw, 0f); instance.transform.localScale = Vector3.one * scale;
        }
    }
}
