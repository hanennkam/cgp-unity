using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEngine.AI;
using Cinemachine;

public class SceneSetupEditor : EditorWindow
{
    [MenuItem("Escape Facility/Setup Scene Level 1")]
    static void SetupScene()
    {
        // Ensure tags exist
        EnsureTag("Medkit");
        EnsureTag("Keycard");
        EnsureTag("ExitZone");
        EnsureTag("Wall");
        EnsureTag("Enemy");
        EnsureTag("Player");

        // Ensure layers exist
        EnsureLayer(8, "Ground");
        EnsureLayer(9, "Enemy");

        // Create Ground
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.layer = 8;
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(3f, 1f, 3f);
        DestroyImmediate(ground.GetComponent<MeshCollider>());
        MeshCollider mc = ground.AddComponent<MeshCollider>();
        mc.sharedMesh = Resources.GetBuiltinResource<Mesh>("New-Plane.fbx");
        ground.isStatic = true;

        // Set Ground material to dark grey
        MeshRenderer groundRenderer = ground.GetComponent<MeshRenderer>();
        groundRenderer.material.color = new Color(0.3f, 0.3f, 0.35f);

        // Create NavMesh surface (baked at runtime via build settings)
        ground.AddComponent<NavMeshSurface>();

        // --- Create Player ---
        GameObject player = new GameObject("Player");
        player.tag = "Player";
        player.transform.position = new Vector3(0f, 1f, -10f);

        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 2f;
        cc.center = new Vector3(0f, 1f, 0f);
        cc.radius = 0.5f;

        MovementStateManager msm = player.AddComponent<MovementStateManager>();
        SerializedObject msmSO = new SerializedObject(msm);
        msmSO.FindProperty("groundLayer").intValue = 1 << 8;
        msmSO.ApplyModifiedProperties();

        PlayerHealth ph = player.AddComponent<PlayerHealth>();
        PlayerCombat pc = player.AddComponent<PlayerCombat>();
        SerializedObject pcSO = new SerializedObject(pc);
        pcSO.FindProperty("enemyLayer").intValue = 1 << 9;
        pcSO.ApplyModifiedProperties();

        player.AddComponent<CollisionHandler>();

        // Camera follow target (child of player for Cinemachine)
        GameObject followTarget = new GameObject("FollowTarget");
        followTarget.transform.SetParent(player.transform);
        followTarget.transform.localPosition = new Vector3(0f, 1.5f, 0f);

        // --- Create Cinemachine Virtual Camera ---
        GameObject cmGameObject = new GameObject("CM VirtualCamera");
        CinemachineVirtualCamera vcam = cmGameObject.AddComponent<CinemachineVirtualCamera>();
        vcam.transform.position = new Vector3(0f, 17f, -12f);
        vcam.transform.rotation = Quaternion.Euler(10f, 0f, 0f);

        CinemachineTransposer transposer = vcam.AddCinemachineComponent<CinemachineTransposer>();
        transposer.m_FollowOffset = new Vector3(0f, 5f, -8f);
        transposer.m_BindingMode = CinemachineTransposer.BindingMode.WorldSpace;

        // Link references
        SerializedObject msmSO2 = new SerializedObject(msm);
        msmSO2.FindProperty("virtualCamera").objectReferenceValue = vcam;
        msmSO2.FindProperty("cameraFollowTarget").objectReferenceValue = followTarget.transform;
        msmSO2.ApplyModifiedProperties();

        // --- Create Canvas ---
        GameObject canvasGO = FindOrCreateCanvas();

        // --- Create GameManager ---
        GameObject gmGO = new GameObject("GameManager");
        GameManager gm = gmGO.AddComponent<GameManager>();

        // --- Build HUD ---
        GameObject hudGO = new GameObject("HealthHUD");
        hudGO.transform.SetParent(canvasGO.transform, false);
        RectTransform hudRT = hudGO.AddComponent<RectTransform>();
        hudRT.anchorMin = new Vector2(0f, 1f);
        hudRT.anchorMax = new Vector2(0f, 1f);
        hudRT.anchoredPosition = new Vector2(220f, -50f);
        hudRT.sizeDelta = new Vector2(400f, 100f);

        // Health bar background
        GameObject barBgGO = new GameObject("HealthBarBg");
        barBgGO.transform.SetParent(hudGO.transform, false);
        Image barBgImg = barBgGO.AddComponent<Image>();
        barBgImg.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
        RectTransform barBgRT = barBgGO.GetComponent<RectTransform>();
        barBgRT.anchorMin = new Vector2(0.5f, 1f);
        barBgRT.anchorMax = new Vector2(0.5f, 1f);
        barBgRT.anchoredPosition = new Vector2(0f, -20f);
        barBgRT.sizeDelta = new Vector2(360f, 24f);

        // Health bar fill
        GameObject barFillGO = new GameObject("HealthBarFill");
        barFillGO.transform.SetParent(barBgGO.transform, false);
        Image barFillImg = barFillGO.AddComponent<Image>();
        barFillImg.color = Color.red;
        barFillImg.type = Image.Type.Filled;
        barFillImg.fillMethod = Image.FillMethod.Horizontal;
        barFillImg.fillAmount = 1f;
        RectTransform barFillRT = barFillGO.GetComponent<RectTransform>();
        barFillRT.anchorMin = Vector2.zero;
        barFillRT.anchorMax = new Vector2(1f, 1f);
        barFillRT.offsetMin = Vector2.zero;
        barFillRT.offsetMax = Vector2.zero;

        // Player Health - link health bar fill
        SerializedObject phSO = new SerializedObject(ph);
        phSO.FindProperty("healthBarFill").objectReferenceValue = barFillImg;
        phSO.ApplyModifiedProperties();

        // Damage overlay (full-screen red flash)
        GameObject dmgOverlay = new GameObject("DamageOverlay");
        dmgOverlay.transform.SetParent(hudGO.transform, false);
        Image dmgImg = dmgOverlay.AddComponent<Image>();
        dmgImg.color = new Color(1f, 0f, 0f, 0f);
        RectTransform dmgRT = dmgOverlay.GetComponent<RectTransform>();
        dmgRT.anchorMin = Vector2.zero;
        dmgRT.anchorMax = Vector2.one;
        dmgRT.offsetMin = Vector2.zero;
        dmgRT.offsetMax = Vector2.zero;

        SerializedObject phSO2 = new SerializedObject(ph);
        phSO2.FindProperty("damageOverlay").objectReferenceValue = dmgImg;
        phSO2.ApplyModifiedProperties();

        // HP Label
        GameObject hpLabel = CreateText("HPLabel", hudGO.transform, "HP: 100", Color.white, 24f);
        RectTransform hpRT = hpLabel.GetComponent<RectTransform>();
        hpRT.anchorMin = new Vector2(0.5f, 0f);
        hpRT.anchorMax = new Vector2(0.5f, 0f);
        hpRT.anchoredPosition = Vector2.zero;
        hpRT.sizeDelta = new Vector2(200f, 30f);

        // --- Create UI panels ---
        GameObject keycardUI = CreateUIPanel("KeycardUI", canvasGO.transform, new Color(0.1f, 0.3f, 0.9f, 0.8f),
            new Vector2(0.5f, 0.4f), new Vector2(300f, 60f));
        CreateText("KeycardText", keycardUI.transform, "KEYCARD ACQUIRED!", Color.white, 20f);

        GameObject medkitUI = CreateUIPanel("MedkitUI", canvasGO.transform, new Color(0.2f, 0.8f, 0.2f, 0.8f),
            new Vector2(0.5f, 0.3f), new Vector2(300f, 60f));
        CreateText("MedkitText", medkitUI.transform, "+25 HP HEALED", Color.white, 20f);

        GameObject accessDeniedUI = CreateUIPanel("AccessDeniedUI", canvasGO.transform, new Color(0.8f, 0.1f, 0.1f, 0.8f),
            new Vector2(0.5f, 0.4f), new Vector2(300f, 60f));
        CreateText("AccessDeniedText", accessDeniedUI.transform, "ACCESS DENIED - Keycard Required", Color.white, 18f);

        GameObject levelCompleteUI = CreateUIPanel("LevelCompleteUI", canvasGO.transform, new Color(0f, 0f, 0f, 0.85f),
            new Vector2(0.5f, 0.5f), new Vector2(400f, 200f));
        CreateText("LevelCompleteTitle", levelCompleteUI.transform, "LEVEL COMPLETE", Color.green, 32f, new Vector2(0f, 40f));
        CreateText("LevelCompleteSub", levelCompleteUI.transform, "You escaped the Prison Block!", Color.white, 18f, new Vector2(0f, -10f));

        GameObject gameOverUI = CreateUIPanel("GameOverUI", canvasGO.transform, new Color(0f, 0f, 0f, 0.85f),
            new Vector2(0.5f, 0.5f), new Vector2(400f, 200f));
        CreateText("GameOverTitle", gameOverUI.transform, "GAME OVER", Color.red, 32f, new Vector2(0f, 40f));
        CreateText("GameOverSub", gameOverUI.transform, "You were eliminated.", Color.white, 18f, new Vector2(0f, -10f));

        // Attack hit feedback
        GameObject attackHitUI = CreateUIPanel("AttackHitUI", canvasGO.transform, new Color(1f, 0.8f, 0f, 0.6f),
            new Vector2(0.5f, 0.6f), new Vector2(200f, 50f));
        CreateText("AttackHitText", attackHitUI.transform, "HIT!", Color.white, 24f);
        attackHitUI.SetActive(false);

        // --- Link GameManager references ---
        SerializedObject gmSO = new SerializedObject(gm);
        gmSO.FindProperty("keycardUI").objectReferenceValue = keycardUI;
        gmSO.FindProperty("medkitUI").objectReferenceValue = medkitUI;
        gmSO.FindProperty("accessDeniedUI").objectReferenceValue = accessDeniedUI;
        gmSO.FindProperty("levelCompleteUI").objectReferenceValue = levelCompleteUI;
        gmSO.FindProperty("gameOverUI").objectReferenceValue = gameOverUI;
        gmSO.ApplyModifiedProperties();

        // Link PlayerHealth gameManager
        SerializedObject phSO3 = new SerializedObject(ph);
        phSO3.FindProperty("gameManager").objectReferenceValue = gm;
        phSO3.ApplyModifiedProperties();

        // Link PlayerCombat attackHitUI
        SerializedObject pcSO2 = new SerializedObject(pc);
        pcSO2.FindProperty("attackHitUI").objectReferenceValue = attackHitUI;
        pcSO2.ApplyModifiedProperties();

        // --- Place Medkit Pickup ---
        GameObject medkit = CreateBoxPickup("Medkit", new Vector3(3f, 0.5f, -8f), TagManagerGetTag("Medkit"), new Color(0f, 1f, 0f));
        medkit.AddComponent<RotatePickup>();

        // --- Place Keycard Pickup ---
        GameObject keycard = CreateBoxPickup("Keycard", new Vector3(-5f, 0.5f, 5f), TagManagerGetTag("Keycard"), new Color(0f, 0.5f, 1f));
        keycard.AddComponent<RotatePickup>();

        // --- Place Exit Zone ---
        GameObject exitZone = CreateBoxPickup("ExitZone", new Vector3(0f, 0.5f, 12f), TagManagerGetTag("ExitZone"), new Color(1f, 1f, 0f));
        BoxCollider exitCol = exitZone.GetComponent<BoxCollider>();
        exitCol.size = new Vector3(3f, 3f, 2f);
        exitZone.transform.localScale = new Vector3(3f, 3f, 2f);

        // --- Create Enemy ---
        CreateEnemy("Enemy_Guard1", new Vector3(5f, 0f, 3f));
        CreateEnemy("Enemy_Guard2", new Vector3(-4f, 0f, -3f));

        // --- Create Walls ---
        CreateWall("Wall_North", new Vector3(0f, 2f, 15f), new Vector3(30f, 4f, 1f));
        CreateWall("Wall_South", new Vector3(0f, 2f, -15f), new Vector3(30f, 4f, 1f));
        CreateWall("Wall_East", new Vector3(15f, 2f, 0f), new Vector3(1f, 4f, 30f));
        CreateWall("Wall_West", new Vector3(-15f, 2f, 0f), new Vector3(1f, 4f, 30f));

        // Inner walls for cell block layout
        CreateWall("Wall_Inner1", new Vector3(-7f, 2f, 0f), new Vector3(1f, 4f, 8f));
        CreateWall("Wall_Inner2", new Vector3(7f, 2f, 0f), new Vector3(1f, 4f, 8f));

        Debug.Log("Escape Facility - Level 1 scene setup complete! Tags, layers, objects, and UI created.");
    }

    static GameObject FindOrCreateCanvas()
    {
        Canvas existingCanvas = Object.FindObjectOfType<Canvas>();
        if (existingCanvas != null)
            return existingCanvas.gameObject;

        GameObject canvasGO = new GameObject("Canvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        canvasGO.AddComponent<GraphicRaycaster>();
        return canvasGO;
    }

    static GameObject CreateUIPanel(string name, Transform parent, Color color, Vector2 anchorPos, Vector2 sizeDelta)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent, false);
        Image img = panel.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        RectTransform rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = anchorPos;
        rt.anchorMax = anchorPos;
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = sizeDelta;
        panel.SetActive(false);
        return panel;
    }

    static GameObject CreateText(string name, Transform parent, string text, Color color, float fontSize, Vector2? offset = null)
    {
        GameObject textGO = new GameObject(name);
        textGO.transform.SetParent(parent, false);
        Text t = textGO.AddComponent<Text>();
        t.text = text;
        t.color = color;
        t.fontSize = (int)fontSize;
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.alignment = TextAnchor.MiddleCenter;
        RectTransform rt = textGO.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = offset ?? Vector2.zero;
        rt.sizeDelta = new Vector2(380f, 40f);
        return textGO;
    }

    static GameObject CreateBoxPickup(string name, Vector3 position, int tagIndex, Color color)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.position = position;
        go.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
        go.tag = name;
        go.layer = 0;
        DestroyImmediate(go.GetComponent<MeshCollider>());
        BoxCollider bc = go.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        MeshRenderer mr = go.GetComponent<MeshRenderer>();
        mr.material.color = color;
        return go;
    }

    static void CreateEnemy(string name, Vector3 position)
    {
        GameObject enemy = new GameObject(name);
        enemy.tag = "Enemy";
        enemy.layer = 9;
        enemy.transform.position = position;

        // Add visual representation
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = "Body";
        body.transform.SetParent(enemy.transform);
        body.transform.localPosition = new Vector3(0f, 1f, 0f);
        body.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        DestroyImmediate(body.GetComponent<CapsuleCollider>());
        MeshRenderer bodyRenderer = body.GetComponent<MeshRenderer>();
        bodyRenderer.material.color = new Color(0.8f, 0.1f, 0.1f);

        // Head indicator
        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.name = "Head";
        head.transform.SetParent(enemy.transform);
        head.transform.localPosition = new Vector3(0f, 1.8f, 0f);
        head.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
        DestroyImmediate(head.GetComponent<SphereCollider>());
        MeshRenderer headRenderer = head.GetComponent<MeshRenderer>();
        headRenderer.material.color = new Color(1f, 0.2f, 0.2f);

        // Add NavMeshAgent
        NavMeshAgent agent = enemy.AddComponent<NavMeshAgent>();
        agent.stoppingDistance = 1.5f;

        // Add EnemyHealth
        enemy.AddComponent<EnemyHealth>();

        // Add EnemyAI
        EnemyAI ai = enemy.AddComponent<EnemyAI>();
        SerializedObject aiSO = new SerializedObject(ai);
        aiSO.FindProperty("playerLayer").intValue = 1;
        aiSO.ApplyModifiedProperties();

        // Add box collider for overlap sphere detection
        BoxCollider enemyCol = enemy.AddComponent<BoxCollider>();
        enemyCol.center = new Vector3(0f, 1f, 0f);
        enemyCol.size = new Vector3(1f, 2f, 1f);
    }

    static void CreateWall(string name, Vector3 position, Vector3 scale)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = name;
        wall.tag = "Wall";
        wall.transform.position = position;
        wall.transform.localScale = scale;
        wall.isStatic = true;
        MeshRenderer wallRenderer = wall.GetComponent<MeshRenderer>();
        wallRenderer.material.color = new Color(0.5f, 0.5f, 0.55f);
    }

    static int TagManagerGetTag(string tag)
    {
        // Return -1 for runtime tag lookup, Unity handles by string
        // This is just for the AddTag call path
        return 0;
    }

    static void EnsureTag(string tag)
    {
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tagsProp = tagManager.FindProperty("tags");

        for (int i = 0; i < tagsProp.arraySize; i++)
        {
            if (tagsProp.GetArrayElementAtIndex(i).stringValue == tag)
                return;
        }

        tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
        tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1).stringValue = tag;
        tagManager.ApplyModifiedProperties();
    }

    static void EnsureLayer(int layerIndex, string layerName)
    {
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty layersProp = tagManager.FindProperty("layers");

        for (int i = 8; i < 32; i++)
        {
            SerializedProperty sp = layersProp.GetArrayElementAtIndex(i);
            if (sp.stringValue == layerName)
                return;
        }

        SerializedProperty targetSp = layersProp.GetArrayElementAtIndex(layerIndex);
        if (string.IsNullOrEmpty(targetSp.stringValue))
        {
            targetSp.stringValue = layerName;
            tagManager.ApplyModifiedProperties();
        }
    }
}

// Simple rotation for pickup items
public class RotatePickup : MonoBehaviour
{
    void Update()
    {
        transform.Rotate(Vector3.up, 45f * Time.deltaTime);
    }
}