using UnityEngine;
using UnityEngine.SceneManagement;

public class CanvasEvent : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
