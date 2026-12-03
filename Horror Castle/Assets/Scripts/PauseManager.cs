using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [SerializeField]
    private GameObject canvas;

    [SerializeField]
    private GameObject continueButton;

    private InputActionMap playerMap;
    private InputAction pauseAction;
    private InputAction resumeAction;
    private bool paused = false;

    void Start()
    {
        playerMap = InputSystem.actions.FindActionMap("Player");
        pauseAction = playerMap.FindAction("Pause");
        resumeAction = InputSystem.actions.FindAction("Resume");
    }

    void Update()
    {
        if (paused)
        {
            if (resumeAction.WasPressedThisFrame())
            {
                Resume();
            }
        }
        else if (pauseAction.WasPressedThisFrame())
        {
            Pause();
        }
    }

    private void Pause()
    {
        paused = true;
        Time.timeScale = 0;
        canvas.SetActive(true);
        EventSystem.current.SetSelectedGameObject(continueButton);
        playerMap.Disable();
    }

    private void Resume()
    {
        paused = false;
        Time.timeScale = 1;
        canvas.SetActive(false);
        playerMap.Enable();
    }

    public void OnContinue()
    {
        Resume();
    }

    public void OnExit()
    {
        Time.timeScale = 1;
        playerMap.Enable();
        SceneManager.LoadScene(0);
    }
}
