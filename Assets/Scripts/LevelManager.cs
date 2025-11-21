using UnityEngine;
using TMPro;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("Links")]
    public LevelGenerator levelGenerator;
    public EnemySpawner enemySpawner;

    [Header("Player")]
    public Transform player;
    public Health Health;

    [Header("UI")]
    public TextMeshProUGUI levelText;
    public int currentLevel = 1;

   

    void Awake()
    {
        Instance = this;
    }

    private int collectibleRemaining = 0;
    private int collectibleRequirement = 0;

    void Start()
    {
        UpdateLevelUI();

        levelGenerator.ScaleMapForLevel(currentLevel);
        levelGenerator.GenerateLevelWithRetries();

        CountCollectiblesForLevel();

        ResetPlayerPosition();
        enemySpawner.OnLevelUp(currentLevel);
    }

    private void CountCollectiblesForLevel()
    {
        int total = GameObject.FindGameObjectsWithTag("Collectible").Length;

        //karena ada bug tagnya ngawur yag harusnya 1 jadi 2 jadi ku kurangin 1 tiap level
        collectibleRequirement = Mathf.Max(0, total - (currentLevel - 1));

       
        collectibleRemaining = collectibleRequirement;

        Debug.Log($"LEVEL {currentLevel} → total = {total}, required = {collectibleRequirement}");
    }

    public void OnItemCollected()
    {
        collectibleRemaining--;

        Debug.Log("Collectible needed left: " + collectibleRemaining);

        if (collectibleRemaining <= 0)
        {
            LevelUp();
        }
    }

    private void LevelUp()
    {
        Debug.Log($"LEVEL UP! New Level: {currentLevel + 1}");

        enemySpawner.DestroyAllEnemies();

        currentLevel++;

        if (Health != null)
            Health.heal(10);

        levelGenerator.ScaleMapForLevel(currentLevel);
        levelGenerator.GenerateLevelWithRetries();

        CountCollectiblesForLevel();

        ResetPlayerPosition();
        enemySpawner.OnLevelUp(currentLevel);

        UpdateLevelUI();
    }

    private void UpdateLevelUI()
    {
        if (levelText != null)
            levelText.text = "LEVEL " + currentLevel;
    }

    public void ResetPlayerPosition()
    {
        if (player == null || levelGenerator == null) return;

        var start = levelGenerator.latestStartPosition;
        player.position = new Vector3(start.x + 0.5f, start.y + 0.5f, 0);
    }
}
