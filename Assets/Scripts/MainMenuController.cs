using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private Behaviour playerController;
    [SerializeField] private GameObject controlsPanel;
    [SerializeField] private GameObject pauseCanvas;

    private void Start()
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (playerController != null)
        {
            playerController.enabled = false;
        }

        if (controlsPanel != null)
        {
            controlsPanel.SetActive(false);
        }

        if (pauseCanvas != null)
        {
            pauseCanvas.SetActive(false);
        }
    }

    public void StartGame()
    {
        Time.timeScale = 1f;

        if (playerController != null)
        {
            playerController.enabled = true;
        }

        if (pauseCanvas != null)
        {
            pauseCanvas.SetActive(true);
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        gameObject.SetActive(false);
    }

    public void ShowControls()
    {
        if (controlsPanel != null)
        {
            controlsPanel.SetActive(true);
        }
    }

    public void HideControls()
    {
        if (controlsPanel != null)
        {
            controlsPanel.SetActive(false);
        }
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}