using UnityEngine;

public class AutoCameraSize : MonoBehaviour
{
    public float normalSize = 4.77f;
    public float referenceAspect = 2.2f;

    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
    }

    void Update()
    {
        float size = normalSize * referenceAspect / cam.aspect;

        cam.orthographicSize = Mathf.Max(normalSize, size);
    }
}