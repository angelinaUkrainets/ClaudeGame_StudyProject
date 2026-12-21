using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Shared helpers for the editor scripts that build scenes (PlayerSceneBuilder, CollectorSceneBuilder).
public static class SceneBuilderUtils
{
    public const string PlayerLayerName = "Player";
    public const string GroundLayerName = "Ground";

    private const string PlaceholderSpritePath = "UI/Skin/UISprite.psd";
    private static readonly Color BackgroundColor = new Color(0.12f, 0.14f, 0.2f);

    // Returns the index of each named layer. Shows a dialog and returns false if any layer is missing
    // (layers are added manually in Project Settings → Tags and Layers).
    public static bool TryGetLayers(out int playerLayer, out int groundLayer)
    {
        playerLayer = LayerMask.NameToLayer(PlayerLayerName);
        groundLayer = LayerMask.NameToLayer(GroundLayerName);
        if (playerLayer >= 0 && groundLayer >= 0)
            return true;

        EditorUtility.DisplayDialog("Missing layers",
            $"Add the \"{PlayerLayerName}\" and \"{GroundLayerName}\" layers in Project Settings → Tags and Layers.",
            "OK");
        return false;
    }

    // Asks before overwriting an existing scene and before discarding unsaved changes in open scenes.
    public static bool ConfirmNewScene(string scenePath)
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) != null &&
            !EditorUtility.DisplayDialog("Scene already exists",
                $"{scenePath} already exists. Overwrite it?", "Overwrite", "Cancel"))
        {
            return false;
        }

        return EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
    }

    // Built-in white sprite used as placeholder art for every block.
    public static Sprite LoadPlaceholderSprite()
    {
        Sprite sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>(PlaceholderSpritePath);
        if (sprite == null)
            Debug.LogWarning("Built-in sprite not found: objects will be invisible, but colliders will still work.");
        return sprite;
    }

    public static Camera CreateCamera(Vector3 position, float orthographicSize)
    {
        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = position;

        var camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = orthographicSize;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = BackgroundColor;

        cameraObject.AddComponent<AudioListener>();
        return camera;
    }

    // A rectangle with a sprite and a BoxCollider2D. Size is set through a sliced sprite
    // instead of scale, so flipping the player via localScale.x works correctly.
    public static GameObject CreateBlock(string name, Transform parent, Vector2 position, Vector2 size,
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
