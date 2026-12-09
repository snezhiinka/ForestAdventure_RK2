using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization.Settings;
using TMPro;
using System.Collections;

// RK2: "WATCH AD +1 HP" button on the Game Over screen.
// 1. The player loses all hearts -> Game Over.
// 2. The player watches a Rewarded Ad.
// 3. Only after the SDK confirms the reward -> 1 heart and continue.
// Can be used once per level attempt (Restart reloads the scene).
public class ReviveWithAd : MonoBehaviour
{
    public Health playerHealth;
    public Player2D player;
    public Button button;
    public TMP_Text label;

    private bool used;
    private bool waitingForAd;

    void Awake()
    {
        if (button == null)
            button = GetComponent<Button>();

        if (label == null)
            label = GetComponentInChildren<TMP_Text>(true);

        if (player == null)
            player = FindFirstObjectByType<Player2D>();

        if (playerHealth == null && player != null)
            playerHealth = player.GetComponent<Health>();
    }

    void OnEnable()
    {
        // after a revive the button stays hidden (SetActive(false)),
        // so the player can use the ad only once per attempt
        if (button != null)
            button.interactable = !waitingForAd;
    }

    public void WatchAd()
    {
        if (used || waitingForAd) return;

        if (playerHealth == null || !playerHealth.IsDead)
            return;

        if (AdsManager.Instance == null)
        {
            ShowMessage("ad_not_ready");
            return;
        }

        waitingForAd = true;
        button.interactable = false;

        bool started = AdsManager.Instance.ShowRewarded(
            OnRewardConfirmed, OnAdClosed);

        if (!started)
        {
            waitingForAd = false;
            button.interactable = true;
            ShowMessage("ad_not_ready");
        }
    }

    // called by AdsManager only when the reward is confirmed
    void OnRewardConfirmed()
    {
        if (this == null || used) return;

        used = true;

        if (player != null)
            player.MoveToSafePosition();

        playerHealth.Revive(1);

        // every GameManager2D in the scene continues the level
        GameManager2D[] managers =
            FindObjectsByType<GameManager2D>(FindObjectsSortMode.None);

        foreach (GameManager2D manager in managers)
            manager.Revive();

        gameObject.SetActive(false);
        Debug.Log("RK2: player revived after Rewarded Ad");
    }

    void OnAdClosed(bool rewarded)
    {
        if (this == null) return;

        waitingForAd = false;

        if (rewarded) return;

        // Ad closed early or failed: no reward,
        // the game stays on the Game Over screen.
        Time.timeScale = 0f;

        if (button != null)
            button.interactable = true;
    }

    void ShowMessage(string key)
    {
        if (label == null || !gameObject.activeInHierarchy) return;

        StopAllCoroutines();
        StartCoroutine(MessageRoutine(key));
    }

    IEnumerator MessageRoutine(string key)
    {
        string oldText = label.text;

        var request = LocalizationSettings.StringDatabase
            .GetLocalizedStringAsync("UI_Texts", key);

        yield return request;

        if (!string.IsNullOrEmpty(request.Result))
            label.text = request.Result.ToUpperInvariant();

        yield return new WaitForSecondsRealtime(1.5f);

        label.text = oldText;
    }
}
