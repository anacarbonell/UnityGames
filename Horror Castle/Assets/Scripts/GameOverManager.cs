using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [SerializeField]
    private GameObject canvas;

    [SerializeField]
    private GameObject retryButton;

    [SerializeField]
    private Health health;

    private InputActionMap playerMap;

    private bool gameOver = false;

    void Start()
    {
        playerMap = InputSystem.actions.FindActionMap("Player");
    }

    void Update()
    {
        if (!gameOver && health.CurrentHealth == 0)
        {
            StopGame();
        }
    }

    private void StopGame()
    {
        gameOver = true;
        Time.timeScale = 0;
        canvas.SetActive(true);
        EventSystem.current.SetSelectedGameObject(retryButton);
        playerMap.Disable();
    }

    public void OnRetry()
    {
        Time.timeScale = 1;
        playerMap.Enable();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void OnExit()
    {
        Time.timeScale = 1;
        playerMap.Enable();
        SceneManager.LoadScene(0);
    }
}
