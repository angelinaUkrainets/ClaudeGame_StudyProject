using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Editor script: builds a test scene with a player and platforms.
// Menu: Tools → Create Player Scene
public static class PlayerSceneBuilder
{
    private const string ScenePath = "Assets/Scenes/PlayerTest.unity";

    private static readonly Color PlayerColor = new Color(0.25f, 0.6f, 1f);
    private static readonly Color GroundColor = new Color(0.35f, 0.3f, 0.25f);
    private static readonly Color PlatformColor = new Color(0.45f, 0.75f, 0.35f);

    [MenuItem("Tools/Create Player Scene")]
    private static void BuildScene()
    {
        if (!SceneBuilderUtils.TryGetLayers(out int playerLayer, out int groundLayer))
            return;

        if (!SceneBuilderUtils.ConfirmNewScene(ScenePath))
            return;

        Sprite sprite = SceneBuilderUtils.LoadPlaceholderSprite();

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        SceneBuilderUtils.CreateCamera(new Vector3(0f, 1.5f, -10f), 6f);
        CreateLevel(sprite, groundLayer);
        GameObject player = CreatePlayer(sprite, playerLayer, groundLayer);

        Selection.activeGameObject = player;
        EditorSceneManager.SaveScene(scene, ScenePath);
        Debug.Log($"Scene created: {ScenePath}");
    }

    private static void CreateLevel(Sprite sprite, int groundLayer)
    {
        Transform level = new GameObject("Level").transform;

        SceneBuilderUtils.CreateBlock("Floor", level, new Vector2(0f, -3.5f), new Vector2(25f, 1f), sprite, GroundColor, groundLayer);
        SceneBuilderUtils.CreateBlock("Platform 1", level, new Vector2(-5f, -1f), new Vector2(4f, 0.5f), sprite, PlatformColor, groundLayer);
        SceneBuilderUtils.CreateBlock("Platform 2", level, new Vector2(1f, 1f), new Vector2(3.5f, 0.5f), sprite, PlatformColor, groundLayer);
        SceneBuilderUtils.CreateBlock("Platform 3", level, new Vector2(6f, 3f), new Vector2(3f, 0.5f), sprite, PlatformColor, groundLayer);
    }

    private static GameObject CreatePlayer(Sprite sprite, int playerLayer, int groundLayer)
    {
        var size = new Vector2(0.8f, 1f);
        GameObject player = SceneBuilderUtils.CreateBlock("Player", null, new Vector2(-8f, -2.5f), size, sprite, PlayerColor, playerLayer);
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
}
