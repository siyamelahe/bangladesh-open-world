using UnityEngine;

public class BangladeshWorldBootstrap : MonoBehaviour
{
    [Header("Prototype world")]
    [Min(10)] public int buildingPairs = 12;
    public float roadLength = 180f;
    public bool generateOnAwake = true;

    private void Awake()
    {
        if (generateOnAwake) GenerateWorld();
    }

    [ContextMenu("Generate Bangladesh Prototype World")]
    public void GenerateWorld()
    {
        if (transform.childCount > 0) return;

        Material groundMat = MakeMaterial(new Color(0.20f, 0.28f, 0.20f));
        Material roadMat = MakeMaterial(new Color(0.13f, 0.14f, 0.15f));
        Material sidewalkMat = MakeMaterial(new Color(0.48f, 0.46f, 0.40f));
        Material buildingA = MakeMaterial(new Color(0.67f, 0.60f, 0.49f));
        Material buildingB = MakeMaterial(new Color(0.42f, 0.54f, 0.55f));
        Material greenMat = MakeMaterial(new Color(0.10f, 0.34f, 0.20f));
        Material laneMat = MakeMaterial(new Color(0.90f, 0.78f, 0.42f));

        CreateCube("Ground", new Vector3(0f, -0.6f, 0f), new Vector3(120f, 1f, roadLength + 40f), groundMat);
        CreateCube("MainRoad", new Vector3(0f, -0.05f, 0f), new Vector3(12f, 0.2f, roadLength), roadMat);
        CreateCube("LeftSidewalk", new Vector3(-7.2f, 0.05f, 0f), new Vector3(2.4f, 0.3f, roadLength), sidewalkMat);
        CreateCube("RightSidewalk", new Vector3(7.2f, 0.05f, 0f), new Vector3(2.4f, 0.3f, roadLength), sidewalkMat);

        for (int z = -((int)roadLength / 2); z < roadLength / 2; z += 8)
            CreateCube("RoadMarking", new Vector3(0f, 0.07f, z), new Vector3(0.16f, 0.025f, 3.5f), laneMat);

        for (int i = 0; i < buildingPairs; i++)
        {
            float z = -roadLength * 0.46f + i * (roadLength * 0.92f / Mathf.Max(1, buildingPairs - 1));
            float heightL = 5f + (i % 4) * 2.2f;
            float heightR = 6f + ((i + 2) % 5) * 1.8f;
            CreateBuilding("DhakaBlock_L_" + i, new Vector3(-14f, heightL * 0.5f, z), new Vector3(9f, heightL, 8f), i % 2 == 0 ? buildingA : buildingB);
            CreateBuilding("DhakaBlock_R_" + i, new Vector3(14f, heightR * 0.5f, z + 3f), new Vector3(9f, heightR, 8f), i % 2 == 0 ? buildingB : buildingA);
            if (i % 2 == 0)
            {
                CreateCube("TreeTrunk_" + i, new Vector3(-9.5f, 1.2f, z), new Vector3(0.45f, 2.4f, 0.45f), sidewalkMat);
                CreateCube("TreeCanopy_" + i, new Vector3(-9.5f, 3.1f, z), new Vector3(2.2f, 2.2f, 2.2f), greenMat);
                CreateCube("TreeTrunkR_" + i, new Vector3(9.5f, 1.2f, z + 2f), new Vector3(0.45f, 2.4f, 0.45f), sidewalkMat);
                CreateCube("TreeCanopyR_" + i, new Vector3(9.5f, 3.1f, z + 2f), new Vector3(2.2f, 2.2f, 2.2f), greenMat);
            }
        }

        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.SetParent(transform, false);
        player.transform.position = new Vector3(0f, 1.1f, -roadLength * 0.38f);
        Collider primitiveCollider = player.GetComponent<Collider>();
        if (primitiveCollider != null) Destroy(primitiveCollider);
        CharacterController controller = player.AddComponent<CharacterController>();
        controller.height = 1.8f;
        controller.radius = 0.35f;
        player.AddComponent<ThirdPersonPlayer>();
        Renderer playerRenderer = player.GetComponent<Renderer>();
        if (playerRenderer != null) playerRenderer.material = MakeMaterial(new Color(0.92f, 0.16f, 0.40f));

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.transform.SetParent(transform, false);
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.tag = "MainCamera";
        camera.fieldOfView = 65f;
        cameraObject.AddComponent<AudioListener>();
        CameraFollow follow = cameraObject.AddComponent<CameraFollow>();
        follow.target = player.transform;
        cameraObject.transform.position = player.transform.position + new Vector3(0f, 4f, -6f);
        cameraObject.transform.LookAt(player.transform.position + Vector3.up * 1.3f);

        GameObject sun = new GameObject("BangladeshDaylight");
        sun.transform.SetParent(transform, false);
        sun.transform.rotation = Quaternion.Euler(45f, -28f, 0f);
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.1f;
        RenderSettings.ambientLight = new Color(0.58f, 0.60f, 0.63f);
    }

    private void CreateBuilding(string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject building = CreateCube(name, position, scale, material);
        for (float y = 1.4f; y < scale.y - 0.5f; y += 2.2f)
        {
            for (float x = -scale.x * 0.32f; x <= scale.x * 0.32f; x += 2.2f)
            {
                GameObject window = CreateCube(name + "_Window", position + new Vector3(x, y - scale.y * 0.5f, -scale.z * 0.5f - 0.015f), new Vector3(0.8f, 1.1f, 0.05f), MakeMaterial(new Color(0.18f, 0.25f, 0.29f)));
            }
        }
    }

    private GameObject CreateCube(string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.SetParent(transform, false);
        obj.transform.position = position;
        obj.transform.localScale = scale;
        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer != null && material != null) renderer.sharedMaterial = material;
        return obj;
    }

    private Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        material.color = color;
        return material;
    }
}
