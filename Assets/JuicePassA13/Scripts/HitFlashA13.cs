
using UnityEngine;
using System.Collections;

public class HitFlashA13 : MonoBehaviour
{
    public float flashDuration = 0.15f;

    private SpriteRenderer sr;
    private MaterialPropertyBlock properties;
    private Coroutine flashCoroutine;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        properties = new MaterialPropertyBlock();
    }

    public void Flash()
    {
        if (sr == null) return;

        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(FlashEffect());
    }

    IEnumerator FlashEffect()
    {
        SetFlash(1f);

        yield return new WaitForSecondsRealtime(flashDuration);

        SetFlash(0f);
        flashCoroutine = null;
    }

    void SetFlash(float amount)
    {
        sr.GetPropertyBlock(properties);
        properties.SetFloat("_FlashAmount", amount);
        sr.SetPropertyBlock(properties);
    }

    void OnDisable()
    {
        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = null;

        if (sr != null)
            SetFlash(0f);
    }
}
