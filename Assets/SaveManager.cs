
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

    // RK2: settings that were in PlayerPrefs are now in the same file.
    // Old save files without these fields still load (default values).
    public bool musicOn = true;
    public string playerName = "";
    public string language = "en";
    public int playerColor = 0;
    public bool oldPrefsMoved = false;
}

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    public ForestSaveData data = new ForestSaveData();

    string savePath;

    // RK2: SaveManager exists in every scene, also when a level
    // is started directly in the Editor (no "missing SaveManager").
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void CreateOnStart()
    {
        if (Instance == null)
            new GameObject("SaveManager").AddComponent<SaveManager>();
    }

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
        MoveOldPlayerPrefs();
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

    // RK2: one time only — old PlayerPrefs keys are copied into save.json
    // and deleted, so the player keeps name, language and music on/off.
    void MoveOldPlayerPrefs()
    {
        if (data.oldPrefsMoved)
            return;

        data.playerName = PlayerPrefs.GetString("PlayerName", data.playerName);
        data.language = PlayerPrefs.GetString("Language", data.language);
        data.musicOn = PlayerPrefs.GetInt("Music", data.musicOn ? 1 : 0) == 1;
        data.playerColor = PlayerPrefs.GetInt("PlayerColor", data.playerColor);

        // volume: only if the JSON file had no own value yet
        if (Mathf.Approximately(data.musicVolume, 1f))
            data.musicVolume = PlayerPrefs.GetFloat("Volume", data.musicVolume);

        if (Mathf.Approximately(data.soundVolume, 1f))
            data.soundVolume = PlayerPrefs.GetFloat("SFXVolume", data.soundVolume);

        string[] oldKeys =
        {
            "PlayerName", "Language", "Music", "PlayerColor",
            "Volume", "SFXVolume", "Fullscreen",
            "A12_MusicVolume", "A12_SfxVolume"
        };

        foreach (string key in oldKeys)
            PlayerPrefs.DeleteKey(key);

        PlayerPrefs.Save();

        data.oldPrefsMoved = true;
        Debug.Log("Old PlayerPrefs moved to save.json");
    }

    public void SaveMusicOn(bool isOn)
    {
        data.musicOn = isOn;
        Save();
    }

    public void SavePlayerName(string playerName)
    {
        data.playerName = playerName;
        Save();
    }

    public void SaveLanguage(string code)
    {
        data.language = code;
        Save();
    }

    public void SavePlayerColor(int index)
    {
        data.playerColor = index;
        Save();
    }

    // Settings "Reset" button: same result as before (name, language,
    // music on/off and colour go back to default; levels stay)
    public void ResetProfile()
    {
        data.playerName = "";
        data.language = "en";
        data.musicOn = true;
        data.playerColor = 0;
        Save();
    }

    public void SaveSettings(float music, float sound)
    {
        data.musicVolume = Mathf.Clamp01(music);
        data.soundVolume = Mathf.Clamp01(sound);

        Save();
    }

    // Levels "Reset progress" button: levels, score and volume
    // go back to default; name and language are kept
    public void ResetProgress()
    {
        ForestSaveData fresh = new ForestSaveData();

        fresh.playerName = data.playerName;
        fresh.language = data.language;
        fresh.musicOn = data.musicOn;
        fresh.playerColor = data.playerColor;
        fresh.oldPrefsMoved = true;

        data = fresh;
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
