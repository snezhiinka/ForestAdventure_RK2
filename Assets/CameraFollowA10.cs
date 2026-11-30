
using UnityEngine;

public class CameraFollowA10 : MonoBehaviour
{
    public Transform target;
    public float smooth = 5f;
    public float heightThreshold = 1.5f;

    // A13: Screen Shake
    public float shakeDuration = 0.15f;
    public float shakeStrength = 0.15f;

    private float shakeTimer;
    private Vector3 cameraPosition;

    private float startX;
    private float startY;
    private float startZ;
    private float playerStartY;

    void Start()
    {
        startX = transform.position.x;
        startY = transform.position.y;
        startZ = transform.position.z;

        cameraPosition = transform.position;

        if (target != null)
            playerStartY = target.position.y;
    }

    void LateUpdate()
    {
        if (target == null) return;

        float x = Mathf.Max(startX, target.position.x);

        float height = target.position.y
                     - playerStartY
                     - heightThreshold;

        float y = startY + Mathf.Max(0f, height);

        Vector3 wanted = new Vector3(x, y, startZ);

        cameraPosition = Vector3.Lerp(
            cameraPosition,
            wanted,
            smooth * Time.deltaTime
        );

        // A13: Add shake to camera position
        if (shakeTimer > 0f)
        {
            Vector2 offset =
                Random.insideUnitCircle * shakeStrength;

            transform.position = cameraPosition +
                new Vector3(offset.x, offset.y, 0f);

            shakeTimer -= Time.unscaledDeltaTime;
        }
        else
        {
            transform.position = cameraPosition;
        }
    }

    public void Shake()
    {
        shakeTimer = shakeDuration;
    }
}
