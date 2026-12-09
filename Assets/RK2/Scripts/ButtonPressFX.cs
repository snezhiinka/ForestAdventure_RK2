using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

// RK2: soft "squeeze" animation when a button is pressed.
// It is added automatically to every Button in every scene.
public class ButtonPressFX : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public float pressedScale = 0.92f;
    public float speed = 18f;

    private Vector3 normalScale;
    private float target = 1f;
    private float current = 1f;
    private Button button;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        SceneManager.sceneLoaded += (scene, mode) => AddToAllButtons();
        AddToAllButtons();
    }

    static void AddToAllButtons()
    {
        Button[] buttons = FindObjectsByType<Button>(
            FindObjectsInactive.Include);

        foreach (Button b in buttons)
        {
            if (b.GetComponent<ButtonPressFX>() == null)
                b.gameObject.AddComponent<ButtonPressFX>();
        }
    }

    void Awake()
    {
        normalScale = transform.localScale;
        button = GetComponent<Button>();
    }

    void OnDisable()
    {
        // never stay "pressed" when a panel closes
        target = 1f;
        current = 1f;
        transform.localScale = normalScale;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (button != null && !button.interactable) return;
        target = pressedScale;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        target = 1f;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        target = 1f;
    }

    void Update()
    {
        if (Mathf.Approximately(current, target)) return;

        // unscaled time: also works on the pause / Game Over screen
        current = Mathf.Lerp(current, target,
            1f - Mathf.Exp(-speed * Time.unscaledDeltaTime));

        if (Mathf.Abs(current - target) < 0.002f)
            current = target;

        transform.localScale = normalScale * current;
    }
}
