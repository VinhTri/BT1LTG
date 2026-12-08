using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Quản lý các thao tác chuyển cảnh trên màn hình Menu.
/// </summary>
public class MenuController : MonoBehaviour
{
    /// <summary>
    /// Chuyển sang màn chơi Level1 khi người chơi bấm nút Play.
    /// </summary>
    public void PlayGame()
    {
        Debug.Log("[CubeRunner] Loading Level1...");
        SceneManager.LoadScene("Level1");
    }
}

