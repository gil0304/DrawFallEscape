using System.Collections.Generic;
using UnityEngine;

public class LineDrawer : MonoBehaviour
{
    [Header("References")]
    public GameManager gameManager;

    [Header("Line Settings")]
    public Material lineMaterial;
    public PhysicsMaterial2D linePhysicsMaterial;
    public float lineWidth = 0.12f;
    public float minPointDistance = 0.12f;
    public float lineLifeTime = 5f;
    public int maxActiveLines = 5;

    private Camera mainCamera;
    private LineRenderer currentLineRenderer;
    private EdgeCollider2D currentEdgeCollider;

    private readonly List<Vector2> points = new List<Vector2>();
    private readonly List<GameObject> activeLines = new List<GameObject>();

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (gameManager != null && !gameManager.IsPlaying)
        {
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            StartLine();
        }

        if (Input.GetMouseButton(0))
        {
            AddPoint();
        }

        if (Input.GetMouseButtonUp(0))
        {
            FinishLine();
        }
    }

    void StartLine()
    {
        points.Clear();
        RemoveNullLines();

        GameObject lineObject = new GameObject("DrawnLine");

        currentLineRenderer = lineObject.AddComponent<LineRenderer>();

        if (lineMaterial != null)
        {
            currentLineRenderer.material = lineMaterial;
        }
        else
        {
            currentLineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        }

        currentLineRenderer.startWidth = lineWidth;
        currentLineRenderer.endWidth = lineWidth;
        currentLineRenderer.positionCount = 0;
        currentLineRenderer.useWorldSpace = true;
        currentLineRenderer.numCapVertices = 8;
        currentLineRenderer.numCornerVertices = 8;
        currentLineRenderer.sortingOrder = 20;
        currentLineRenderer.startColor = Color.cyan;
        currentLineRenderer.endColor = Color.cyan;

        currentEdgeCollider = lineObject.AddComponent<EdgeCollider2D>();
        currentEdgeCollider.edgeRadius = lineWidth * 0.5f;

        if (linePhysicsMaterial != null)
        {
            currentEdgeCollider.sharedMaterial = linePhysicsMaterial;
        }

        Rigidbody2D lineRigidbody = lineObject.AddComponent<Rigidbody2D>();
        lineRigidbody.bodyType = RigidbodyType2D.Static;

        activeLines.Add(lineObject);

        if (activeLines.Count > maxActiveLines)
        {
            GameObject oldestLine = activeLines[0];
            activeLines.RemoveAt(0);

            if (oldestLine != null)
            {
                Destroy(oldestLine);
            }
        }

        Destroy(lineObject, lineLifeTime);
    }

    void AddPoint()
    {
        if (currentLineRenderer == null || currentEdgeCollider == null || mainCamera == null)
        {
            return;
        }

        Vector3 mousePosition = Input.mousePosition;
        mousePosition.z = 10f;

        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(mousePosition);
        Vector2 newPoint = new Vector2(worldPosition.x, worldPosition.y);

        if (points.Count > 0)
        {
            float distance = Vector2.Distance(points[points.Count - 1], newPoint);

            if (distance < minPointDistance)
            {
                return;
            }
        }

        points.Add(newPoint);

        currentLineRenderer.positionCount = points.Count;
        currentLineRenderer.SetPosition(points.Count - 1, new Vector3(newPoint.x, newPoint.y, 0f));

        if (points.Count >= 2)
        {
            currentEdgeCollider.points = points.ToArray();
        }
    }

    void FinishLine()
    {
        if (points.Count < 2)
        {
            if (currentLineRenderer != null)
            {
                activeLines.Remove(currentLineRenderer.gameObject);
                Destroy(currentLineRenderer.gameObject);
            }
        }

        currentLineRenderer = null;
        currentEdgeCollider = null;
        points.Clear();
    }

    public void ClearAllLines()
    {
        for (int i = activeLines.Count - 1; i >= 0; i--)
        {
            if (activeLines[i] != null)
            {
                Destroy(activeLines[i]);
            }
        }

        activeLines.Clear();
        points.Clear();

        currentLineRenderer = null;
        currentEdgeCollider = null;
    }

    void RemoveNullLines()
    {
        for (int i = activeLines.Count - 1; i >= 0; i--)
        {
            if (activeLines[i] == null)
            {
                activeLines.RemoveAt(i);
            }
        }
    }
}