using UnityEngine;

public class CharacterVisual : MonoBehaviour
{
    [Header("References")]
    public SpriteRenderer targetRenderer;

    [Header("Visual Settings")]
    public float worldSize = 0.8f;
    public Color fallbackColor = Color.white;
    public int sortingOrder = 5;

    void Awake()
    {
        SetupRenderer();
    }

    void Start()
    {
        EnsureSpriteExists();
        FitToWorldSize();
    }

    void SetupRenderer()
    {
        if (targetRenderer == null)
        {
            targetRenderer = GetComponent<SpriteRenderer>();
        }

        if (targetRenderer == null)
        {
            targetRenderer = gameObject.AddComponent<SpriteRenderer>();
        }

        targetRenderer.color = Color.white;
        targetRenderer.sortingOrder = sortingOrder;
    }

    public void ApplySprite(Sprite sprite)
    {
        SetupRenderer();

        if (sprite != null)
        {
            targetRenderer.sprite = sprite;
        }
        else
        {
            EnsureSpriteExists();
        }

        targetRenderer.color = Color.white;
        targetRenderer.sortingOrder = sortingOrder;

        FitToWorldSize();
    }

    public void FitToWorldSize()
    {
        SetupRenderer();

        if (targetRenderer.sprite == null)
        {
            EnsureSpriteExists();
        }

        if (targetRenderer.sprite == null)
        {
            return;
        }

        transform.localScale = Vector3.one;

        float width = targetRenderer.sprite.bounds.size.x;
        float height = targetRenderer.sprite.bounds.size.y;
        float largestSize = Mathf.Max(width, height);

        if (largestSize <= 0f)
        {
            return;
        }

        float scale = worldSize / largestSize;
        transform.localScale = Vector3.one * scale;
    }

    void EnsureSpriteExists()
    {
        SetupRenderer();

        if (targetRenderer.sprite != null)
        {
            return;
        }

        targetRenderer.sprite = CreateFallbackCircleSprite(fallbackColor);
    }

    Sprite CreateFallbackCircleSprite(Color color)
    {
        int size = 256;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);

        float radius = size * 0.5f;
        Vector2 center = new Vector2(radius, radius);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center);

                if (distance <= radius)
                {
                    texture.SetPixel(x, y, color);
                }
                else
                {
                    texture.SetPixel(x, y, Color.clear);
                }
            }
        }

        texture.Apply();
        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;

        Rect rect = new Rect(0, 0, size, size);
        Vector2 pivot = new Vector2(0.5f, 0.5f);

        return Sprite.Create(texture, rect, pivot, 100f);
    }
}