
using UnityEngine;
using TMPro;

public class FPSCounterA13 : MonoBehaviour
{
    public TMP_Text fpsText;

    private float timer;
    private int frames;

    void Update()
    {
        timer += Time.unscaledDeltaTime;
        frames++;

        if (timer >= 0.5f)
        {
            float fps = frames / timer;

            if (fpsText != null)
            {
                fpsText.text = "FPS: " +
                    Mathf.RoundToInt(fps);
            }

            timer = 0f;
            frames = 0;
        }
    }
}
