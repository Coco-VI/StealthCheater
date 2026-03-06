using UnityEngine;
using UnityEngine.SceneManagement;

public class AutoReturnToMenu : MonoBehaviour
{
    public float delay = 5f;

    void Start()
    {
        Invoke("ReturnToMenu", delay);
    }

    void ReturnToMenu()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene("Menu");
    }
}