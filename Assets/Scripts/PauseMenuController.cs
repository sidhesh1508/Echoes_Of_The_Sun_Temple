using UnityEngine;
using UnityEngine.InputSystem;
public class PauseMenuController : MonoBehaviour
{
    [SerializeField] private Behaviour playerController;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject mainMenuCanvas;

    private void Start()
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;

        if (playerController != null)
        {
            playerController.enabled = false;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
        }
    }

    public void ResumeGame()
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        Time.timeScale = 1f;

        if (playerController != null)
        {
            playerController.enabled = true;
        }
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ExitToMenu()
    {
        Time.timeScale = 0f;

        if (playerController != null)
        {
            playerController.enabled = false;
        }

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (mainMenuCanvas != null)
        {
            mainMenuCanvas.SetActive(true);
        }

        gameObject.SetActive(false);
    }
    private void Update()
    {
        if (pausePanel != null &&
            !pausePanel.activeSelf &&
            Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            PauseGame();
        }
    }
}