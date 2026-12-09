
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager2D : MonoBehaviour
{
    public GameObject winPanel;
    public GameObject losePanel;
    public GameObject bossBar;
    public GameObject gameHUD;
    public string nextLevelName;
    public GameObject pausePanel;

    // A13: Victory particles
    public GameObject winVFX;

    private bool gameEnded = false;
    private bool bossBarWasActive = false;
    private Coroutine loseRoutine;

    public bool IsGameEnded
    {
        get { return gameEnded; }
    }

    void Start()
    {
        Time.timeScale = 1f;
        SetPauseAudio(false);

        if (winPanel != null)
            winPanel.SetActive(false);

        if (losePanel != null)
            losePanel.SetActive(false);

        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    public void WinGame()
    {
        if (gameEnded) return;

        CancelHitFeedback();

        gameEnded = true;

        // A12: Victory sound
        if (SoundManagerA12.Instance != null)
            SoundManagerA12.Instance.PlayVictory();

        SaveLevelProgress();

        // A13: Victory particles
        Player2D player =
            FindFirstObjectByType<Player2D>();

        if (player != null && winVFX != null)
        {
            Instantiate(
                winVFX,
                player.transform.position,
                Quaternion.identity
            );
        }

        StartCoroutine(WinDelay());
    }

    // A13: Wait for victory particles
    IEnumerator WinDelay()
    {
        Time.timeScale = 0f;

        yield return new WaitForSecondsRealtime(1.5f);

        if (gameHUD != null)
            gameHUD.SetActive(false);

        if (bossBar != null)
            bossBar.SetActive(false);

        string nextScene = GetNextLevel();

        if (!string.IsNullOrEmpty(nextScene) &&
            Application.CanStreamedLevelBeLoaded(nextScene))
        {
            Time.timeScale = 1f;
            SceneFader.LoadScene(nextScene);
        }
        else
        {
            if (!string.IsNullOrEmpty(nextScene))
                Debug.LogError(
                    "Scene not in Build Profiles: " + nextScene
                );

            if (winPanel != null)
                winPanel.SetActive(true);

            Time.timeScale = 0f;
        }
    }

    string GetNextLevel()
    {
        LevelLoader loader =
            FindFirstObjectByType<LevelLoader>();

        if (loader != null && loader.levels != null)
        {
            string currentScene =
                SceneManager.GetActiveScene().name;

            for (int i = 0; i < loader.levels.Length; i++)
            {
                LevelData level = loader.levels[i];

                if (level != null &&
                    level.sceneName == currentScene)
                {
                    if (i + 1 < loader.levels.Length &&
                        loader.levels[i + 1] != null)
                    {
                        return loader.levels[i + 1].sceneName;
                    }

                    return "";
                }
            }
        }

        return nextLevelName;
    }

    public void LoseGame()
    {
        if (gameEnded) return;

        CancelHitFeedback();

        gameEnded = true;

        // A12: Defeat sound
        if (SoundManagerA12.Instance != null)
            SoundManagerA12.Instance.PlayDefeat();

        loseRoutine = StartCoroutine(LoseDelay());
    }

    // A13: Wait for death particles
    IEnumerator LoseDelay()
    {
        Time.timeScale = 0f;

        yield return new WaitForSecondsRealtime(0.9f);

        if (gameHUD != null)
            gameHUD.SetActive(false);

        if (bossBar != null)
        {
            bossBarWasActive = bossBar.activeSelf;
            bossBar.SetActive(false);
        }

        if (losePanel != null)
            losePanel.SetActive(true);

        loseRoutine = null;
    }

    // RK2: continue the same level after a Rewarded Ad.
    // Coins, enemies and level progress stay as they are.
    public void Revive()
    {
        if (!gameEnded) return;

        if (loseRoutine != null)
        {
            StopCoroutine(loseRoutine);
            loseRoutine = null;
        }

        CancelHitFeedback();

        gameEnded = false;

        if (losePanel != null)
            losePanel.SetActive(false);

        if (gameHUD != null)
            gameHUD.SetActive(true);

        if (bossBar != null && bossBarWasActive)
            bossBar.SetActive(true);

        Time.timeScale = 1f;
        SetPauseAudio(false);
    }

    public void PauseGame()
    {
        if (gameEnded || pausePanel == null) return;

        CancelHitFeedback();

        pausePanel.SetActive(true);
        Time.timeScale = 0f;

        SetPauseAudio(true);

        // A11 fix: progress and settings are written to save.json on pause
        if (SaveManager.Instance != null)
            SaveManager.Instance.Save();
    }

    public void ContinueGame()
    {
        if (gameEnded) return;

        CancelHitFeedback();

        if (pausePanel != null)
            pausePanel.SetActive(false);

        Time.timeScale = 1f;

        SetPauseAudio(false);
    }

    public void PlayAgain()
    {
        CancelHitFeedback();

        Time.timeScale = 1f;
        SetPauseAudio(false);

        SceneFader.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void MainMenu()
    {
        CancelHitFeedback();

        Time.timeScale = 1f;
        SetPauseAudio(false);

        SceneFader.LoadScene("Main menu");
    }

    // A13: Prevent Hit Stop conflicts
    void CancelHitFeedback()
    {
        HitStopA13 hitStop =
            FindAnyObjectByType<HitStopA13>();

        if (hitStop != null)
        {
            hitStop.CancelHitStop();
        }
    }

    // A12: AudioMixer snapshot control
    void SetPauseAudio(bool paused)
    {
        PauseAudioA12 audio =
            FindFirstObjectByType<PauseAudioA12>();

        if (audio == null)
        {
            Debug.LogWarning("A12: PauseAudioA12 NOT FOUND");
            return;
        }

        if (paused)
        {
            audio.PauseSound();
            Debug.Log("A12: PAUSED snapshot called");
        }
        else
        {
            audio.ResumeSound();
            Debug.Log("A12: NORMAL snapshot called");
        }
    }

    void SaveLevelProgress()
    {
        if (SaveManager.Instance == null)
            return;

        LevelLoader loader =
            FindFirstObjectByType<LevelLoader>();

        if (loader == null || loader.levels == null)
            return;

        string sceneName =
            SceneManager.GetActiveScene().name;

        for (int i = 0; i < loader.levels.Length; i++)
        {
            LevelData level = loader.levels[i];

            if (level != null &&
                level.sceneName == sceneName)
            {
                int levelNumber = i + 1;
                int score = 0;

                Player2D player =
                    FindFirstObjectByType<Player2D>();

                if (player != null &&
                    level.coinItem != null)
                {
                    score = player.GetCoinCount() *
                        level.coinItem.pointsPerCoin;
                }

                SaveManager.Instance.CompleteLevel(
                    levelNumber,
                    score,
                    loader.levels.Length
                );

                Debug.Log("Level score: " + score);
                Debug.Log("Completed level: " + levelNumber);
                return;
            }
        }
    }
}
