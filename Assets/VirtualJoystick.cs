using UnityEngine;
using UnityEngine.EventSystems;

public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform handle;

    private RectTransform rectTransform;
    private Vector2 inputVector = Vector2.zero;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    void Start()
    {
        ResetHandle();
    }

    void OnDisable()
    {
        ResetHandle();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        MoveHandle(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        MoveHandle(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        ResetHandle();
    }

    public Vector2 GetInput()
    {
        return inputVector;
    }

    void MoveHandle(PointerEventData eventData)
    {
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rectTransform, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
        {
            return;
        }

        float handleRadius = handle != null ? handle.rect.width * 0.5f : 0f;
        float radius = Mathf.Min(rectTransform.rect.width, rectTransform.rect.height) * 0.5f - handleRadius;
        if (radius <= 0f) return;

        Vector2 offset = localPoint - rectTransform.rect.center;
        inputVector = Vector2.ClampMagnitude(offset / radius, 1f);

        if (handle != null) handle.anchoredPosition = inputVector * radius;
    }

    void ResetHandle()
    {
        inputVector = Vector2.zero;
        if (handle != null) handle.anchoredPosition = Vector2.zero;
    }
}
