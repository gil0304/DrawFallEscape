using UnityEngine;

public class ScreenBounds : MonoBehaviour
{
    public Camera targetCamera;
    public float wallThickness = 0.5f;
    public float heightPadding = 6f;
    public PhysicsMaterial2D wallPhysicsMaterial;

    private GameObject leftWall;
    private GameObject rightWall;

    void Start()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        leftWall = CreateWall("LeftWall");
        rightWall = CreateWall("RightWall");
    }

    void LateUpdate()
    {
        UpdateWalls();
    }

    GameObject CreateWall(string wallName)
    {
        GameObject wall = new GameObject(wallName);
        wall.transform.SetParent(transform);

        Rigidbody2D wallRigidbody = wall.AddComponent<Rigidbody2D>();
        wallRigidbody.bodyType = RigidbodyType2D.Static;

        BoxCollider2D wallCollider = wall.AddComponent<BoxCollider2D>();

        if (wallPhysicsMaterial != null)
        {
            wallCollider.sharedMaterial = wallPhysicsMaterial;
        }

        return wall;
    }

    void UpdateWalls()
    {
        if (targetCamera == null || leftWall == null || rightWall == null)
        {
            return;
        }

        float halfHeight = targetCamera.orthographicSize;
        float halfWidth = halfHeight * targetCamera.aspect;

        float wallHeight = halfHeight * 2f + heightPadding;
        float cameraY = targetCamera.transform.position.y;
        float cameraX = targetCamera.transform.position.x;

        UpdateWall(
            leftWall,
            new Vector2(wallThickness, wallHeight),
            new Vector3(cameraX - halfWidth - wallThickness / 2f, cameraY, 0f)
        );

        UpdateWall(
            rightWall,
            new Vector2(wallThickness, wallHeight),
            new Vector3(cameraX + halfWidth + wallThickness / 2f, cameraY, 0f)
        );
    }

    void UpdateWall(GameObject wall, Vector2 size, Vector3 position)
    {
        wall.transform.position = position;

        BoxCollider2D wallCollider = wall.GetComponent<BoxCollider2D>();

        if (wallCollider != null)
        {
            wallCollider.size = size;
        }
    }
}