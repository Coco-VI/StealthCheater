using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    Playing,
    Copying,
    Spotted_GameOver,
    Win
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameState currentState = GameState.Playing;

    [Header("Win Condition")]
    public int totalObjectsRequired = 3;
    private int completedObjects = 0;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void SetState(GameState newState)
    {
        currentState = newState;
        Debug.Log("État du jeu : " + newState);

        if (newState == GameState.Spotted_GameOver)
            Time.timeScale = 0f;

        if (newState == GameState.Win)
            Time.timeScale = 0f;
    }

    public void ObjectCompleted()
    {
        if (currentState != GameState.Playing)
            return;

        completedObjects++;

        Debug.Log("Objets complétés : " + completedObjects + " / " + totalObjectsRequired);

        if (completedObjects >= totalObjectsRequired)
        {
            SceneManager.LoadScene("Win");
        }
    }
}