
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public LevelData[] levels;

    public Transform player;
    public Transform goal;

    void Awake()
    {
        string sceneName = SceneManager.GetActiveScene().name;

        if (levels == null || levels.Length == 0)
        {
            Debug.LogError("No LevelData assigned!");
            return;
        }

        LevelData data = null;

        // First, find LevelData by scene name
        foreach (LevelData level in levels)
        {
            if (level != null &&
                !string.IsNullOrEmpty(level.sceneName) &&
                level.sceneName.Trim() == sceneName)
            {
                data = level;
                break;
            }
        }

        // Backup: recognize our three A11 scenes
        if (data == null)
        {
            int index = -1;

            if (sceneName == "Forest_Level1_A11")
                index = 0;
            else if (sceneName == "Forest_Level2_A11")
                index = 1;
            else if (sceneName == "Forest_Data_A11")
                index = 2;

            if (index >= 0 && index < levels.Length)
            {
                data = levels[index];

                if (data != null)
                    Debug.LogWarning(
                        "Check Scene Name in " + data.name
                    );
            }
        }

        if (data == null)
        {
            Debug.LogError("LevelData not found: " + sceneName);
            return;
        }

        if (player == null || goal == null)
        {
            Debug.LogError("Player or Goal is missing!");
            return;
        }

        if (data.enemyPrefabs == null ||
            data.enemySpawnPositions == null ||
            data.enemyPrefabs.Length !=
            data.enemySpawnPositions.Length)
        {
            Debug.LogError("Enemy data is incorrect!");
            return;
        }

        // Set player and exit positions

        player.position = data.playerSpawnPosition;


        // goal.position = data.goalPosition;



        // Disable existing enemies
        GameObject[] oldEnemies =
            GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject oldEnemy in oldEnemies)
        {
            oldEnemy.SetActive(false);
        }

        // Create enemies from LevelData
        for (int i = 0; i < data.enemyPrefabs.Length; i++)
        {
            if (data.enemyPrefabs[i] == null)
                continue;

            GameObject enemy = Instantiate(
                data.enemyPrefabs[i],
                data.enemySpawnPositions[i],
                Quaternion.identity
            );

            PatrollerA10 patroller =
                enemy.GetComponent<PatrollerA10>();

            if (patroller != null)
                patroller.player = player;

            ShooterEnemyA10 shooter =
                enemy.GetComponent<ShooterEnemyA10>();

            if (shooter != null)
                shooter.player = player;

            ChargerA10 charger =
                enemy.GetComponent<ChargerA10>();

            if (charger != null)
                charger.player = player;
        }

        Debug.Log("Loaded level: " + data.levelName);
    }
}
