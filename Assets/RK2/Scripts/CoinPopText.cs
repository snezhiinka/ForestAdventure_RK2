using UnityEngine;
using TMPro;

// RK2: golden "+1" that flies up and fades out when a coin is collected.
// It is a tiny object that lives 0.7 seconds, so it is cheap on mobile.
public class CoinPopText : MonoBehaviour
{
    public float lifeTime = 0.7f;
    public float riseSpeed = 1.6f;

    private TextMeshPro text;
    private float timer;
    private Vector3 startScale;

    public static void Spawn(Vector3 position)
    {
        GameObject popup = new GameObject("CoinPopText");
        popup.transform.position = position + new Vector3(0f, 0.4f, 0f);

        TextMeshPro tmp = popup.AddComponent<TextMeshPro>();
        tmp.text = "+1";
        tmp.fontSize = 4f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(1f, 0.85f, 0.25f);
        tmp.sortingOrder = 50;

        popup.AddComponent<CoinPopText>();
    }

    void Start()
    {
        text = GetComponent<TextMeshPro>();
        startScale = transform.localScale;
    }

    void Update()
    {
        timer += Time.deltaTime;
        float t = timer / lifeTime;

        transform.position += Vector3.up * riseSpeed * Time.deltaTime;

        // quick "pop" at the start, then fade out
        float pop = t < 0.2f ? Mathf.Lerp(0.6f, 1.2f, t / 0.2f)
                             : Mathf.Lerp(1.2f, 1f, (t - 0.2f) / 0.8f);
        transform.localScale = startScale * pop;

        Color c = text.color;
        c.a = 1f - Mathf.Clamp01((t - 0.4f) / 0.6f);
        text.color = c;

        if (t >= 1f)
            Destroy(gameObject);
    }
}
