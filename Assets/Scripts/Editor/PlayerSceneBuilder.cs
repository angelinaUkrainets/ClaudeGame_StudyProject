using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Editor script: builds a test scene with a player and platforms.
// Menu: Tools → Create Player Scene
public static class PlayerSceneBuilder
{
    private const string ScenePath = "Assets/Scenes/PlayerTest.unity";
    private const string PlayerLayerName = "Player";
    private const string GroundLayerName = "Ground";

    private static readonly Color PlayerColor = new Color(0.25f, 0.6f, 1f);
    private static readonly Color GroundColor = new Color(0.35f, 0.3f, 0.25f);
    private static readonly Color PlatformColor = new Color(0.45f, 0.75f, 0.35f);

    [MenuItem("Tools/Create Player Scene")]
    private static void BuildScene()
    {
        // Check the layers (added manually in Project Settings → Tags and Layers)
        int playerLayer = LayerMask.NameToLayer(PlayerLayerName);
        int groundLayer = LayerMask.NameToLayer(GroundLayerName);
        if (playerLayer < 0 || groundLayer < 0)
        {
            EditorUtility.DisplayDialog("Missing layers",
                $"Add the \"{PlayerLayerName}\" and \"{GroundLayerName}\" layers in Project Settings → Tags and Layers.",
                "OK");
            return;
        }

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null &&
            !EditorUtility.DisplayDialog("Scene already exists",
                $"{ScenePath} already exists. Overwrite it?", "Overwrite", "Cancel"))
        {
            return;
        }

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        Sprite sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        if (sprite == null)
            Debug.LogWarning("Built-in sprite not found: objects will be invisible, but colliders will still work.");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        CreateCamera();
        CreateLevel(sprite, groundLayer);
        GameObject player = CreatePlayer(sprite, playerLayer, groundLayer);

        Selection.activeGameObject = player;
        EditorSceneManager.SaveScene(scene, ScenePath);
        Debug.Log($"Scene created: {ScenePath}");
    }

    private static void CreateCamera()
    {
        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 1.5f, -10f);

        var camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 6f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.12f, 0.14f, 0.2f);

        cameraObject.AddComponent<AudioListener>();
    }

    private static void CreateLevel(Sprite sprite, int groundLayer)
    {
        var level = new GameObject("Level");

        CreateBlock("Floor", level.transform, new Vector2(0f, -3.5f), new Vector2(22f, 1f), sprite, GroundColor, groundLayer);
        CreateBlock("Platform 1", level.transform, new Vector2(-5f, -1f), new Vector2(4f, 0.5f), sprite, PlatformColor, groundLayer);
        CreateBlock("Platform 2", level.transform, new Vector2(1f, 1f), new Vector2(3.5f, 0.5f), sprite, PlatformColor, groundLayer);
        CreateBlock("Platform 3", level.transform, new Vector2(6f, 3f), new Vector2(3f, 0.5f), sprite, PlatformColor, groundLayer);
    }

    private static GameObject CreatePlayer(Sprite sprite, int playerLayer, int groundLayer)
    {
        var size = new Vector2(0.8f, 1f);
        GameObject player = CreateBlock("Player", null, new Vector2(-8f, -2.5f), size, sprite, PlayerColor, playerLayer);
        player.tag = "Player";
        player.GetComponent<SpriteRenderer>().sortingOrder = 10;

        var rb = player.AddComponent<Rigidbody2D>();
        rb.gravityScale = 3f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        // Ground check point at the player's feet
        var groundCheck = new GameObject("GroundCheck");
        groundCheck.transform.SetParent(player.transform, false);
        groundCheck.transform.localPosition = new Vector3(0f, -size.y / 2f, 0f);

        var movement = player.AddComponent<PlayerMovement>();

        // Private [SerializeField] fields are set through SerializedObject
        var serialized = new SerializedObject(movement);
        serialized.FindProperty("_groundCheck").objectReferenceValue = groundCheck.transform;
        serialized.FindProperty("_groundCheckSize").vector2Value = new Vector2(size.x * 0.9f, 0.1f);
        serialized.FindProperty("_groundLayer").intValue = 1 << groundLayer;
        serialized.ApplyModifiedPropertiesWithoutUndo();

        return player;
    }

    // A rectangle with a sprite and a BoxCollider2D. Size is set through a sliced sprite
    // instead of scale, so flipping the player via localScale.x works correctly.
    private static GameObject CreateBlock(string name, Transform parent, Vector2 position, Vector2 size,
        Sprite sprite, Color color, int layer)
    {
        var block = new GameObject(name);
        block.layer = layer;
        block.transform.SetParent(parent, false);
        block.transform.position = position;

        var renderer = block.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        renderer.drawMode = SpriteDrawMode.Sliced;
        renderer.size = size;

        var collider = block.AddComponent<BoxCollider2D>();
        collider.size = size;

        return block;
    }
}
