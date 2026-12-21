using UnityEngine;

// Keeps everything inside the camera view: builds invisible left/right walls and a ceiling
// around the visible area of an orthographic camera. Walls have no friction, so the player
// slides down them instead of sticking mid-jump.
public class ArenaBounds : MonoBehaviour
{
    [Tooltip("Camera whose visible area is the arena. Uses Camera.main when empty")]
    [SerializeField] private Camera _camera;
    [SerializeField] private float _wallThickness = 1f;
    [SerializeField] private bool _addCeiling = true;

    private BoxCollider2D _leftWall;
    private BoxCollider2D _rightWall;
    private BoxCollider2D _ceiling;
    private PhysicsMaterial2D _noFriction;
    private float _lastAspect;
    private float _lastOrthographicSize;

    // Visible area of the camera in world units (for spawners)
    public Rect Bounds { get; private set; }

    private void Awake()
    {
        if (_camera == null)
            _camera = Camera.main;

        if (_camera == null || !_camera.orthographic)
        {
            Debug.LogError("ArenaBounds needs an orthographic camera.", this);
            enabled = false;
            return;
        }

        _noFriction = new PhysicsMaterial2D("ArenaNoFriction") { friction = 0f, bounciness = 0f };

        _leftWall = CreateWall("Left Wall");
        _rightWall = CreateWall("Right Wall");
        if (_addCeiling)
            _ceiling = CreateWall("Ceiling");

        Rebuild();
    }

    private void Update()
    {
        // The window size can change at runtime (e.g. a resized browser tab in WebGL)
        if (!Mathf.Approximately(_camera.aspect, _lastAspect) ||
            !Mathf.Approximately(_camera.orthographicSize, _lastOrthographicSize))
        {
            Rebuild();
        }
    }

    private void OnDestroy()
    {
        if (_noFriction != null)
            Destroy(_noFriction);
    }

    private BoxCollider2D CreateWall(string wallName)
    {
        var wall = new GameObject(wallName);
        wall.transform.SetParent(transform, false);

        var box = wall.AddComponent<BoxCollider2D>();
        box.sharedMaterial = _noFriction;
        return box;
    }

    private void Rebuild()
    {
        _lastAspect = _camera.aspect;
        _lastOrthographicSize = _camera.orthographicSize;

        Bounds = CalculateBounds(_camera);
        Rect b = Bounds;
        float t = _wallThickness;

        // Walls sit just outside the view and are taller than it, so corners have no gaps
        PlaceWall(_leftWall, new Vector2(b.xMin - t / 2f, b.center.y), new Vector2(t, b.height + 2f * t));
        PlaceWall(_rightWall, new Vector2(b.xMax + t / 2f, b.center.y), new Vector2(t, b.height + 2f * t));
        if (_ceiling != null)
            PlaceWall(_ceiling, new Vector2(b.center.x, b.yMax + t / 2f), new Vector2(b.width + 2f * t, t));
    }

    private static void PlaceWall(BoxCollider2D wall, Vector2 worldCenter, Vector2 worldSize)
    {
        wall.transform.position = worldCenter;
        wall.transform.rotation = Quaternion.identity;
        wall.offset = Vector2.zero;

        // Collider size is in local space: undo the parent's scale so the wall keeps its world size
        Vector3 scale = wall.transform.lossyScale;
        wall.size = new Vector2(
            worldSize.x / Mathf.Max(Mathf.Abs(scale.x), Mathf.Epsilon),
            worldSize.y / Mathf.Max(Mathf.Abs(scale.y), Mathf.Epsilon));
    }

    private static Rect CalculateBounds(Camera camera)
    {
        float height = camera.orthographicSize * 2f;
        float width = height * camera.aspect;
        Vector2 center = camera.transform.position;
        return new Rect(center.x - width / 2f, center.y - height / 2f, width, height);
    }

    private void OnDrawGizmos()
    {
        Camera cam = _camera != null ? _camera : Camera.main;
        if (cam == null || !cam.orthographic)
            return;

        Rect b = Application.isPlaying ? Bounds : CalculateBounds(cam);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(b.center, b.size);
    }
}
