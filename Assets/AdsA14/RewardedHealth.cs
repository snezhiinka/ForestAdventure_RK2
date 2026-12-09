using UnityEngine;

public class RewardedHealth : MonoBehaviour
{
    public Health playerHealth;

    public void WatchAd()
    {
        if (playerHealth == null ||
            playerHealth.hp <= 0 ||
            AdsManager.Instance == null)
            return;

        int maxHP = playerHealth.stats != null
            ? Mathf.Clamp(playerHealth.stats.maxHP, 1, 3)
            : 3;

        if (playerHealth.hp >= maxHP)
            return;

        AdsManager.Instance.ShowRewarded(() =>
        {
            if (playerHealth != null)
                playerHealth.Heal(1);
        });
    }
}