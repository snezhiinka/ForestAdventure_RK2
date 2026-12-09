using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.OnScreen;

// RK2 (A10 playtest feedback: "joystick is uncomfortable"):
// floating joystick. An invisible zone covers the lower-left part of the
// screen. Where the finger touches, the joystick ring jumps under the finger;
// when the finger is lifted, the ring goes back to its corner.
// The real input still comes from Unity's OnScreenStick (left stick).
public class FloatingJoystick : MonoBehaviour,
    IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform ring;      // background circle (parent of the knob)
    public OnScreenStick stick;     // the knob

    private Vector2 homePosition;

    void Awake()
    {
        // the stick must listen to UI events from this zone
        if (stick != null)
            stick.useIsolatedInputActions = false;
    }

    void Start()
    {
        if (ring != null)
            homePosition = ring.anchoredPosition;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (ring == null || stick == null) return;

        // move the ring under the finger
        RectTransform parent = (RectTransform)ring.parent;
        Vector2 local;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parent, eventData.position, eventData.pressEventCamera, out local);
        ring.localPosition = local;

        stick.OnPointerDown(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (stick != null)
            stick.OnDrag(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (stick != null)
            stick.OnPointerUp(eventData);

        if (ring != null)
            ring.anchoredPosition = homePosition;
    }

    // the player died / the level was paused while the finger was down
    void OnDisable()
    {
        if (ring != null && homePosition != Vector2.zero)
            ring.anchoredPosition = homePosition;
    }
}
