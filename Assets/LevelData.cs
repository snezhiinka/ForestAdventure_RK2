
using UnityEngine;

[CreateAssetMenu(fileName = "LevelData",
    menuName = "Forest Adventure/Level Data")]
public class LevelData : ScriptableObject
{
    public string levelName;
    public string sceneName;

    public GameObject[] enemyPrefabs;
    public Vector2[] enemySpawnPositions;

    public Vector2 playerSpawnPosition;
    public Vector2 goalPosition;

    public float timeLimit;
    public int requiredCoins;
    public ItemData coinItem;
}
