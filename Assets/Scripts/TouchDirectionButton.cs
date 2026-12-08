using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Xử lý nhấn giữ nút cảm ứng trên UI để điều khiển Player trên thiết bị di động.
/// </summary>
public class TouchDirectionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private Vector2 direction;

    /// <summary>
    /// Gửi hướng di chuyển khi người chơi chạm giữ nút.
    /// </summary>
    public void OnPointerDown(PointerEventData eventData)
    {
        if (playerMovement != null)
        {
            playerMovement.SetTouchInput(direction);
        }
    }

    /// <summary>
    /// Dừng di chuyển khi người chơi thả tay khỏi nút.
    /// </summary>
    public void OnPointerUp(PointerEventData eventData)
    {
        ResetInput();
    }

    /// <summary>
    /// Dừng di chuyển khi ngón tay trượt ra ngoài vùng nút.
    /// </summary>
    public void OnPointerExit(PointerEventData eventData)
    {
        ResetInput();
    }

    private void ResetInput()
    {
        if (playerMovement != null)
        {
            playerMovement.SetTouchInput(Vector2.zero);
        }
    }
}

