using UnityEngine;
using UnityEngine.SceneManagement;
using GoogleMobileAds.Api;
using System;
using System.Collections;

public class AdsManager : MonoBehaviour
{
    public static AdsManager Instance;

    private BannerView bannerView;
    private InterstitialAd interstitialAd;
    private RewardedAd rewardedAd;

    private bool isInitialized;
    private bool isQuitting;

    // RK2: only one full-screen ad at a time
    public bool IsShowingFullscreenAd { get; private set; }

    // RK2: callbacks of the rewarded ad that is on screen now
    private Action rewardCallback;
    private Action<bool> closedCallback;
    private bool rewardEarned;
    private bool finishingRewarded;
    private float lastAdTime = -180f;
    private string previousScene = "Main menu";

#if UNITY_IOS
    private string bannerId =
        "ca-app-pub-3940256099942544/2934735716";

    private string interstitialId =
        "ca-app-pub-3940256099942544/4411468910";

    private string rewardedId =
        "ca-app-pub-3940256099942544/1712485313";
#else
    private string bannerId =
        "ca-app-pub-3940256099942544/6300978111";

    private string interstitialId =
        "ca-app-pub-3940256099942544/1033173712";

    private string rewardedId =
        "ca-app-pub-3940256099942544/5224354917";
#endif

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        previousScene = SceneManager.GetActiveScene().name;

        SceneManager.sceneLoaded += OnSceneLoaded;

        MobileAds.RaiseAdEventsOnUnityMainThread = true;

        MobileAds.Initialize(status =>
        {
            isInitialized = true;

            Debug.Log("AdMob initialized");

            UpdateBanner();
            LoadInterstitial();
            LoadRewarded();
        });
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateBanner();

        bool nextLevel =
            (previousScene == "Forest_Level1_A11" &&
             scene.name == "Forest_Level2_A11") ||
            (previousScene == "Forest_Level2_A11" &&
             scene.name == "Forest_Data_A11");

        previousScene = scene.name;

        if (nextLevel)
            ShowInterstitial();
    }

    // BANNER

    void UpdateBanner()
    {
        if (!isInitialized)
            return;

        if (SceneManager.GetActiveScene().name == "Main menu")
            ShowBanner();
        else
            HideBanner();
    }

    public void ShowBanner()
    {
        if (!isInitialized)
            return;

        if (bannerView == null)
        {
            bannerView = new BannerView(
                bannerId,
                AdSize.Banner,
                AdPosition.Bottom
            );

            bannerView.OnBannerAdLoaded += () =>
            {
                if (SceneManager.GetActiveScene().name
                    != "Main menu")
                    HideBanner();
            };

            bannerView.LoadAd(new AdRequest());
        }
        else
        {
            bannerView.Show();
        }
    }

    public void HideBanner()
    {
        if (bannerView != null)
            bannerView.Hide();
    }

    // INTERSTITIAL

    void LoadInterstitial()
    {
        if (interstitialAd != null)
        {
            interstitialAd.Destroy();
            interstitialAd = null;
        }

        InterstitialAd.Load(
            interstitialId,
            new AdRequest(),
            (InterstitialAd ad, LoadAdError error) =>
            {
                if (error != null || ad == null)
                {
                    Debug.LogWarning(
                        "Interstitial failed: " + error);
                    return;
                }

                interstitialAd = ad;

                // RK2: reload one frame later, not inside the
                // SDK callback (this caused the AdBehaviour error)
                interstitialAd.OnAdFullScreenContentClosed += () =>
                {
                    IsShowingFullscreenAd = false;
                    ReloadLater(false);
                };

                interstitialAd.OnAdFullScreenContentFailed += adError =>
                {
                    IsShowingFullscreenAd = false;
                    ReloadLater(false);
                };

                Debug.Log("Interstitial ready");
            }
        );
    }

    public void ShowInterstitial()
    {
        if (IsShowingFullscreenAd)
            return;

        if (Time.realtimeSinceStartup - lastAdTime < 180f)
            return;

        if (interstitialAd != null &&
            interstitialAd.CanShowAd())
        {
            lastAdTime = Time.realtimeSinceStartup;
            IsShowingFullscreenAd = true;
            interstitialAd.Show();
        }
    }

    // REWARDED

    void LoadRewarded()
    {
        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
            rewardedAd = null;
        }

        RewardedAd.Load(
            rewardedId,
            new AdRequest(),
            (RewardedAd ad, LoadAdError error) =>
            {
                if (error != null || ad == null)
                {
                    Debug.LogWarning(
                        "Rewarded failed: " + error);
                    return;
                }

                rewardedAd = ad;

                rewardedAd.OnAdFullScreenContentClosed += () =>
                {
                    FinishRewarded();
                };

                rewardedAd.OnAdFullScreenContentFailed += adError =>
                {
                    Debug.LogWarning("Rewarded failed to show: " + adError);
                    rewardEarned = false;
                    FinishRewarded();
                };

                Debug.Log("Rewarded ready");
            }
        );
    }

    public bool IsRewardedReady()
    {
        return isInitialized &&
               rewardedAd != null &&
               rewardedAd.CanShowAd();
    }

    // RK2: onReward is called ONLY when the SDK confirms the reward.
    // onClosed(true/false) is called after the ad window is closed.
    // Returns false if the ad cannot be shown now.
    public bool ShowRewarded(Action onReward, Action<bool> onClosed = null)
    {
        if (IsShowingFullscreenAd)
        {
            Debug.LogWarning("Another full-screen ad is open");
            return false;
        }

        if (!IsRewardedReady())
        {
            Debug.LogWarning("Rewarded ad is not ready");

            if (isInitialized && rewardedAd == null)
                LoadRewarded();

            return false;
        }

        rewardCallback = onReward;
        closedCallback = onClosed;
        rewardEarned = false;

        IsShowingFullscreenAd = true;
        lastAdTime = Time.realtimeSinceStartup;

        rewardedAd.Show((Reward reward) =>
        {
            Debug.Log("Reward received: " + reward.Amount);
            rewardEarned = true;
        });

        return true;
    }

    // Old A14 method (kept so old buttons still compile)
    public void ShowRewarded(Action giveReward)
    {
        ShowRewarded(giveReward, null);
    }

    void FinishRewarded()
    {
        if (finishingRewarded || isQuitting)
            return;

        finishingRewarded = true;
        StartCoroutine(FinishRewardedLater());
    }

    IEnumerator FinishRewardedLater()
    {
        // On some devices the reward event arrives a moment after
        // the "closed" event, so we wait a little (real time).
        yield return new WaitForSecondsRealtime(0.3f);

        IsShowingFullscreenAd = false;
        finishingRewarded = false;

        Action reward = rewardCallback;
        Action<bool> closed = closedCallback;
        bool earned = rewardEarned;

        rewardCallback = null;
        closedCallback = null;
        rewardEarned = false;

        if (earned)
            reward?.Invoke();

        closed?.Invoke(earned);

        LoadRewarded();
    }

    void ReloadLater(bool rewarded)
    {
        if (isQuitting) return;
        StartCoroutine(ReloadNextFrame(rewarded));
    }

    IEnumerator ReloadNextFrame(bool rewarded)
    {
        yield return null;

        if (rewarded)
            LoadRewarded();
        else
            LoadInterstitial();
    }

    void OnApplicationQuit()
    {
        isQuitting = true;
    }

    void OnDestroy()
    {
        if (Instance != this)
            return;

        SceneManager.sceneLoaded -= OnSceneLoaded;
        Instance = null;

        // RK2: when the game (or Play Mode) is closing, the SDK
        // already removed its own editor placeholders (AdBehaviour).
        // Destroying the ads again here caused the AdBehaviour error.
        if (isQuitting)
            return;

        if (bannerView != null)
            bannerView.Destroy();

        if (interstitialAd != null)
            interstitialAd.Destroy();

        if (rewardedAd != null)
            rewardedAd.Destroy();
    }
}