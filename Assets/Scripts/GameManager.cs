using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public bool HasKey { get; private set; }
    public bool HasStatue { get; private set; }
    public bool HasRelic => HasStatue;
    public bool PuzzleSolved { get; private set; }

    private bool gameEnded;
    private string endMessage = "";

    [SerializeField] private TMP_Text navigationMessageText;
    private string statusMessage =
        "Find the Sun Statue, then return to the starting gate.";
    [SerializeField] private GameObject endPanel;
    [SerializeField] private TMP_Text endMessageText;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }
    private void Start()
    {
        if (navigationMessageText != null)
            navigationMessageText.text = statusMessage;
    }
    public void CollectKey()
    {
        HasKey = true;
    }

    public void MarkPuzzleSolved()
    {
        PuzzleSolved = true;
        statusMessage = "Puzzle solved! Take the statue and return to the entrance.";
    }

    public bool CollectStatue()
    {
        HasStatue = true;
        statusMessage = "Statue collected! Return to the starting gate!";

        if (navigationMessageText != null)
            navigationMessageText.text = statusMessage;

        return true;
    }
    public bool CollectRelic()
    {
        return CollectStatue();
    }

    public void TryEscape()
    {
        if (HasStatue)
        {
            WinGame();
        }
        else
        {
            statusMessage = "Find the Sun Statue before returning!";

            if (navigationMessageText != null)
                navigationMessageText.text = statusMessage;
        }
    }

    public void WinGame()
    {
        EndGame("STATUE SECURED! YOU RETURNED TO THE START!");
    }

    public void LoseGame()
    {
        EndGame("CAUGHT BY A GUARD!");
    }

    private void EndGame(string message)
    {
        if (gameEnded)
            return;

        gameEnded = true;
        endMessage = message;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (endMessageText != null)
            endMessageText.text = message;

        if (endPanel != null)
            endPanel.SetActive(true);
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        StartCoroutine(ReloadSceneAfterClick());
    }

    private IEnumerator ReloadSceneAfterClick()
    {
        yield return null; // Let Unity finish the button click first.
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}