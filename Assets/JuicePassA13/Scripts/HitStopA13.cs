
using UnityEngine;
using System.Collections;

public class HitStopA13 : MonoBehaviour
{
    public float duration = 0.05f;

    private bool stopping = false;

    public void StopTime()
    {
        if (stopping || Time.timeScale != 1f)
            return;

        StartCoroutine(HitStop());
    }

    IEnumerator HitStop()
    {
        stopping = true;

        Time.timeScale = 0f;

        yield return new WaitForSecondsRealtime(duration);

        Time.timeScale = 1f;

        stopping = false;
    }

    public void CancelHitStop()
    {
        if (!stopping) return;

        StopAllCoroutines();
        stopping = false;
        Time.timeScale = 1f;
    }

    void OnDisable()
    {
        CancelHitStop();
    }
}
