using System.Collections.Generic;
using UnityEngine;

public class StageGenerator : MonoBehaviour
{
    [Header("References")]
    public GameManager gameManager;
    public GameObject enemyPrefab;
    public Transform player;

    [Header("Generate Settings")]
    public int initialRowCount = 10;
    public float firstEnemyOffsetY = -4f;
    public float baseVerticalSpacing = 3.4f;
    public float xRange = 2.5f;
    public int laneCount = 5;
    public float removeAbovePlayerDistance = 14f;

    [Header("Enemy Collision Size")]
    public float enemyColliderRadius = 0.35f;

    [Header("Enemy Visual Size")]
    public float enemyWorldSize = 0.7f;

    [Header("Moving Enemy Settings")]
    public int movingEnemyStartScore = 30;
    public float movingEnemyMinX = -2.7f;
    public float movingEnemyMaxX = 2.7f;

    private float nextGenerateY;
    private readonly List<GameObject> generatedEnemies = new List<GameObject>();
    private List<Sprite> enemySprites = new List<Sprite>();

    private struct DifficultySettings
    {
        public int minEnemiesPerRow;
        public int maxEnemiesPerRow;
        public float verticalSpacing;
        public float movingEnemyChance;
        public float movingEnemyMinAmplitude;
        public float movingEnemyMaxAmplitude;
        public float movingEnemyMinSpeed;
        public float movingEnemyMaxSpeed;
    }

    void Update()
    {
        if (gameManager != null && !gameManager.IsPlaying)
        {
            return;
        }

        if (player == null)
        {
            return;
        }

        if (player.position.y < nextGenerateY + 18f)
        {
            GenerateRow();
        }

        RemoveOldEnemies();
    }

    public void StartStage()
    {
        ClearStage();

        enemySprites = CustomImageStore.LoadEnemySprites();

        if (player == null)
        {
            return;
        }

        nextGenerateY = player.position.y + firstEnemyOffsetY;

        for (int i = 0; i < initialRowCount; i++)
        {
            GenerateRow();
        }
    }

    public void ClearStage()
    {
        for (int i = generatedEnemies.Count - 1; i >= 0; i--)
        {
            if (generatedEnemies[i] != null)
            {
                Destroy(generatedEnemies[i]);
            }
        }

        generatedEnemies.Clear();
    }

    void GenerateRow()
    {
        if (enemyPrefab == null)
        {
            return;
        }

        int currentScore = GetCurrentScore();
        DifficultySettings difficulty = GetDifficultySettings(currentScore);

        int safeLaneCount = Mathf.Max(3, laneCount);

        int enemyCount = Random.Range(
            difficulty.minEnemiesPerRow,
            difficulty.maxEnemiesPerRow + 1
        );

        enemyCount = Mathf.Clamp(enemyCount, 1, safeLaneCount - 1);

        List<float> lanePositions = GetLanePositions(safeLaneCount);
        Shuffle(lanePositions);

        for (int i = 0; i < enemyCount; i++)
        {
            float x = lanePositions[i];
            Vector3 position = new Vector3(x, nextGenerateY, 0f);

            GameObject enemy = Instantiate(enemyPrefab, position, Quaternion.identity);

            SetupEnemyCollider(enemy);
            ApplyRandomEnemySprite(enemy);
            TryAddMovingEnemy(enemy, currentScore, difficulty);

            generatedEnemies.Add(enemy);
        }

        nextGenerateY -= difficulty.verticalSpacing;
    }

    DifficultySettings GetDifficultySettings(int score)
    {
        DifficultySettings settings = new DifficultySettings();

        if (score < 20)
        {
            settings.minEnemiesPerRow = 1;
            settings.maxEnemiesPerRow = 1;
            settings.verticalSpacing = 3.6f;
            settings.movingEnemyChance = 0f;
            settings.movingEnemyMinAmplitude = 0f;
            settings.movingEnemyMaxAmplitude = 0f;
            settings.movingEnemyMinSpeed = 0f;
            settings.movingEnemyMaxSpeed = 0f;
            return settings;
        }

        if (score < 50)
        {
            settings.minEnemiesPerRow = 1;
            settings.maxEnemiesPerRow = 2;
            settings.verticalSpacing = 3.4f;
            settings.movingEnemyChance = 0.15f;
            settings.movingEnemyMinAmplitude = 0.5f;
            settings.movingEnemyMaxAmplitude = 1.0f;
            settings.movingEnemyMinSpeed = 0.8f;
            settings.movingEnemyMaxSpeed = 1.2f;
            return settings;
        }

        if (score < 100)
        {
            settings.minEnemiesPerRow = 2;
            settings.maxEnemiesPerRow = 3;
            settings.verticalSpacing = 3.1f;
            settings.movingEnemyChance = 0.3f;
            settings.movingEnemyMinAmplitude = 0.8f;
            settings.movingEnemyMaxAmplitude = 1.4f;
            settings.movingEnemyMinSpeed = 1.0f;
            settings.movingEnemyMaxSpeed = 1.6f;
            return settings;
        }

        if (score < 150)
        {
            settings.minEnemiesPerRow = 2;
            settings.maxEnemiesPerRow = 4;
            settings.verticalSpacing = 2.9f;
            settings.movingEnemyChance = 0.45f;
            settings.movingEnemyMinAmplitude = 1.0f;
            settings.movingEnemyMaxAmplitude = 1.7f;
            settings.movingEnemyMinSpeed = 1.2f;
            settings.movingEnemyMaxSpeed = 2.0f;
            return settings;
        }

        settings.minEnemiesPerRow = 3;
        settings.maxEnemiesPerRow = 4;
        settings.verticalSpacing = 2.7f;
        settings.movingEnemyChance = 0.6f;
        settings.movingEnemyMinAmplitude = 1.2f;
        settings.movingEnemyMaxAmplitude = 2.0f;
        settings.movingEnemyMinSpeed = 1.5f;
        settings.movingEnemyMaxSpeed = 2.4f;

        return settings;
    }

    List<float> GetLanePositions(int count)
    {
        List<float> positions = new List<float>();

        if (count <= 1)
        {
            positions.Add(0f);
            return positions;
        }

        float left = -xRange;
        float right = xRange;
        float step = (right - left) / (count - 1);

        for (int i = 0; i < count; i++)
        {
            positions.Add(left + step * i);
        }

        return positions;
    }

    void Shuffle(List<float> values)
    {
        for (int i = 0; i < values.Count; i++)
        {
            int randomIndex = Random.Range(i, values.Count);

            float temporary = values[i];
            values[i] = values[randomIndex];
            values[randomIndex] = temporary;
        }
    }

    void SetupEnemyCollider(GameObject enemy)
    {
        CircleCollider2D circleCollider = enemy.GetComponent<CircleCollider2D>();

        if (circleCollider == null)
        {
            circleCollider = enemy.AddComponent<CircleCollider2D>();
        }

        circleCollider.radius = enemyColliderRadius;
        circleCollider.offset = Vector2.zero;
        circleCollider.isTrigger = false;

        BoxCollider2D boxCollider = enemy.GetComponent<BoxCollider2D>();

        if (boxCollider != null)
        {
            Destroy(boxCollider);
        }

        enemy.transform.localScale = Vector3.one;
    }

    void ApplyRandomEnemySprite(GameObject enemy)
    {
        CharacterVisual enemyVisual = enemy.GetComponentInChildren<CharacterVisual>();

        if (enemyVisual == null)
        {
            return;
        }

        enemyVisual.worldSize = enemyWorldSize;

        if (enemySprites == null || enemySprites.Count == 0)
        {
            enemyVisual.FitToWorldSize();
            return;
        }

        Sprite selectedSprite = enemySprites[Random.Range(0, enemySprites.Count)];
        enemyVisual.ApplySprite(selectedSprite);
    }

    void TryAddMovingEnemy(
        GameObject enemy,
        int currentScore,
        DifficultySettings difficulty
    )
    {
        if (currentScore < movingEnemyStartScore)
        {
            return;
        }

        if (Random.value > difficulty.movingEnemyChance)
        {
            return;
        }

        MovingEnemy movingEnemy = enemy.GetComponent<MovingEnemy>();

        if (movingEnemy == null)
        {
            movingEnemy = enemy.AddComponent<MovingEnemy>();
        }

        movingEnemy.amplitude = Random.Range(
            difficulty.movingEnemyMinAmplitude,
            difficulty.movingEnemyMaxAmplitude
        );

        movingEnemy.speed = Random.Range(
            difficulty.movingEnemyMinSpeed,
            difficulty.movingEnemyMaxSpeed
        );

        movingEnemy.minX = movingEnemyMinX;
        movingEnemy.maxX = movingEnemyMaxX;
    }

    int GetCurrentScore()
    {
        if (gameManager == null || gameManager.scoreManager == null)
        {
            return 0;
        }

        return gameManager.scoreManager.CurrentScore;
    }

    void RemoveOldEnemies()
    {
        for (int i = generatedEnemies.Count - 1; i >= 0; i--)
        {
            GameObject enemy = generatedEnemies[i];

            if (enemy == null)
            {
                generatedEnemies.RemoveAt(i);
                continue;
            }

            if (enemy.transform.position.y > player.position.y + removeAbovePlayerDistance)
            {
                Destroy(enemy);
                generatedEnemies.RemoveAt(i);
            }
        }
    }
}