using UnityEngine;

public class PrivacyPolicy : MonoBehaviour
{
    public void OpenPrivacyPolicy()
    {
        Application.OpenURL(
            "https://github.com/snezhiinka/ForestAdventure_RK2/blob/mobile-ui/PRIVACY_POLICY.md"
        );
    }
}