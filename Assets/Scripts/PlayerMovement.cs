using UnityEngine;

/// <summary>
/// Điều khiển nhân vật Player di chuyển 2D (top-down) bằng bàn phím, nút cảm ứng hoặc nghiêng máy.
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float tiltSensitivity = 2.0f;

    private Rigidbody2D rb;
    private Vector2 movement;
    private Vector2 touchInput;
    private bool isMovingLogged;

    /// <summary>
    /// Khởi tạo thành phần Rigidbody2D và ghi log khi Level1 bắt đầu.
    /// </summary>
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Debug.Log("[CubeRunner] Level1 started - Player ready.");
    }

    /// <summary>
    /// Đọc input mỗi frame, tạo Vector2 và di chuyển Player mượt theo Time.deltaTime.
    /// </summary>
    private void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");

        if (touchInput.sqrMagnitude > 0.01f)
        {
            moveX = touchInput.x;
            moveY = touchInput.y;
        }
        else if (Mathf.Approximately(moveX, 0f) && Mathf.Approximately(moveY, 0f))
        {
            Vector3 accel = Input.acceleration;
            if (accel.sqrMagnitude > 0.02f)
            {
                moveX = Mathf.Clamp(accel.x * tiltSensitivity, -1f, 1f);
                moveY = Mathf.Clamp(accel.y * tiltSensitivity, -1f, 1f);
            }
        }

        movement = new Vector2(moveX, moveY);
        if (movement.sqrMagnitude > 1f)
        {
            movement.Normalize();
        }

        rb.MovePosition(rb.position + movement * speed * Time.deltaTime);

        LogMovementState();
    }

    /// <summary>
    /// Ghi log ra Console/Logcat khi Player bắt đầu di chuyển.
    /// </summary>
    private void LogMovementState()
    {
        if (movement.sqrMagnitude > 0.01f && !isMovingLogged)
        {
            Debug.Log($"[CubeRunner] Player moving: {movement}");
            isMovingLogged = true;
        }
        else if (movement.sqrMagnitude <= 0.01f)
        {
            isMovingLogged = false;
        }
    }

    /// <summary>
    /// Nhận hướng di chuyển từ các nút cảm ứng trên màn hình Android.
    /// </summary>
    public void SetTouchInput(Vector2 direction)
    {
        touchInput = direction;
    }

    /// <summary>
    /// Phát hiện va chạm Trigger với Coin để nhặt vật phẩm và cộng điểm.
    /// </summary>
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            Destroy(other.gameObject);
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(1);
            }
        }
    }
}

