 using UnityEngine;

public class GameMusic : MonoBehaviour
{
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        // Берём сохранённую громкость
        float savedVolume = SaveManager.Instance.data.musicVolume;
        audioSource.volume = savedVolume;

        // Проверяем, включена ли музыка
        bool musicOn = SaveManager.Instance.data.musicOn;
        audioSource.mute = !musicOn;
    }
}