
using UnityEngine;
using System;
using System.IO;
using System.Collections.Generic;

[Serializable]
public class ForestSaveData
{
    public int version = 1;
    public int lastCompletedLevel = 0;
    public int bestScore = 0;

    public List<int> unlockedLevels = new List<int> { 1 };

    public float musicVolume = 1f;
    public float soundVolume = 1f;
}

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    public ForestSaveData data = new ForestSaveData();

    string savePath;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        savePath = Path.Combine(
            Application.persistentDataPath,
            "save.json"
        );

        Load();
        Save();

        Debug.Log("Save file: " + savePath);
    }

    public void Save()
    {
        try
        {
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(savePath, json);

            Debug.Log("Game saved!");
        }
        catch (Exception e)
        {
            Debug.LogError("Save failed: " + e.Message);
        }
    }

    public void Load()
    {
        try
        {
            if (!File.Exists(savePath))
            {
                data = new ForestSaveData();
                return;
            }

            string json = File.ReadAllText(savePath);

            ForestSaveData loaded =
                JsonUtility.FromJson<ForestSaveData>(json);

            if (loaded == null ||
                loaded.version != 1 ||
                loaded.unlockedLevels == null)
            {
                throw new Exception("Invalid save file");
            }

            data = loaded;

            if (!data.unlockedLevels.Contains(1))
                data.unlockedLevels.Add(1);

            Debug.Log("Game loaded!");
        }
        catch (Exception e)
        {
            Debug.LogWarning(
                "Save damaged. Using defaults: " + e.Message
            );

            data = new ForestSaveData();
        }
    }

    public void CompleteLevel(
        int levelNumber, int score, int totalLevels)
    {
        data.lastCompletedLevel =
            Mathf.Max(data.lastCompletedLevel, levelNumber);

        data.bestScore =
            Mathf.Max(data.bestScore, score);

        int nextLevel = levelNumber + 1;

        if (nextLevel <= totalLevels &&
            !data.unlockedLevels.Contains(nextLevel))
        {
            data.unlockedLevels.Add(nextLevel);
        }

        Save();
    }

    public void SaveSettings(float music, float sound)
    {
        data.musicVolume = Mathf.Clamp01(music);
        data.soundVolume = Mathf.Clamp01(sound);

        Save();
    }

    public void ResetProgress()
    {
        data = new ForestSaveData();
        Save();
    }

    void OnApplicationPause(bool paused)
    {
        if (paused && Instance == this)
            Save();
    }

    void OnApplicationQuit()
    {
        if (Instance == this)
            Save();
    }
}
