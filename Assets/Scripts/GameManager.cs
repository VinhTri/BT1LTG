using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Quản lý điểm số, số lượng Coin còn lại và điều kiện chiến thắng trong Level1.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private GameObject winPanel;

    private int score;
    private int totalCoins;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    /// <summary>
    /// Đếm tổng số Coin trong màn chơi và khởi tạo giao diện điểm số.
    /// </summary>
    private void Start()
    {
        totalCoins = GameObject.FindGameObjectsWithTag("Coin").Length;
        score = 0;

        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }

        UpdateScoreUI();
    }

    /// <summary>
    /// Cộng điểm khi nhặt Coin và kiểm tra điều kiện thắng.
    /// </summary>
    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
        Debug.Log($"[CubeRunner] Coin collected! Score: {score}/{totalCoins}");

        if (totalCoins > 0 && score >= totalCoins)
        {
            ShowWinPanel();
        }
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {score} / {totalCoins}";
        }
    }

    private void ShowWinPanel()
    {
        Debug.Log("[CubeRunner] You Win! All coins collected.");
        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }
    }

    /// <summary>
    /// Quay trở về màn hình Menu chính.
    /// </summary>
    public void ReturnToMenu()
    {
        Debug.Log("[CubeRunner] Returning to Menu...");
        SceneManager.LoadScene("Menu");
    }
}

