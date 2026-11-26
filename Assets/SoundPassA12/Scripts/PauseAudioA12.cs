
using UnityEngine;
using UnityEngine.Audio;
using System.Collections.Generic;

public class PauseAudioA12 : MonoBehaviour
{
    public AudioMixerSnapshot normalSnapshot;
    public AudioMixerSnapshot pausedSnapshot;
    public AudioMixerGroup musicDuckGroup;

    private Dictionary<AudioSource, float> savedVolumes =
        new Dictionary<AudioSource, float>();

    public void PauseSound()
    {
        if (pausedSnapshot != null)
            pausedSnapshot.TransitionTo(0.25f);

        if (savedVolumes.Count > 0 || musicDuckGroup == null)
            return;

        AudioSource[] sources =
            FindObjectsByType<AudioSource>(
                FindObjectsSortMode.None);

        foreach (AudioSource source in sources)
        {
            if (source.isPlaying &&
                source.outputAudioMixerGroup == musicDuckGroup)
            {
                savedVolumes.Add(source, source.volume);
                source.volume *= 0.15f;
            }
        }
    }

    public void ResumeSound()
    {
        if (normalSnapshot != null)
            normalSnapshot.TransitionTo(0.25f);

        foreach (var item in savedVolumes)
        {
            if (item.Key != null)
                item.Key.volume = item.Value;
        }

        savedVolumes.Clear();
    }
}
