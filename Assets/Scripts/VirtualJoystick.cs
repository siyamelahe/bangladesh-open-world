using UnityEngine;
using UnityEngine.EventSystems;
public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    [SerializeField] private RectTransform area;
    [SerializeField] private RectTransform handle;
    [SerializeField, Range(20f, 150f)] private float radius = 70f;
    public Vector2 Input { get; private set; }
    private void Awake() { if (area == null) area = transform as RectTransform; }
    public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);
    public void OnDrag(PointerEventData eventData)
    {
        if (area == null) return;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(area, eventData.position, eventData.pressEventCamera, out Vector2 localPoint)) return;
        Vector2 halfSize = area.rect.size * 0.5f;
        Vector2 normalized = new Vector2(halfSize.x > 0 ? localPoint.x / halfSize.x : 0, halfSize.y > 0 ? localPoint.y / halfSize.y : 0);
        Input = Vector2.ClampMagnitude(normalized, 1f);
        if (handle != null) handle.anchoredPosition = Input * radius;
    }
    public void OnPointerUp(PointerEventData eventData) { Input = Vector2.zero; if (handle != null) handle.anchoredPosition = Vector2.zero; }
}
