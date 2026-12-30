using UnityEngine;
using UnityEngine.EventSystems;
public class MobileHoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public ThirdPersonPlayer player;
    public void OnPointerDown(PointerEventData eventData) { if (player != null) player.SetSprint(true); }
    public void OnPointerUp(PointerEventData eventData) => Release();
    public void OnPointerExit(PointerEventData eventData) => Release();
    private void OnDisable() => Release();
    private void Release() { if (player != null) player.SetSprint(false); }
}
