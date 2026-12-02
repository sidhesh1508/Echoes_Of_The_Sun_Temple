using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public bool HasKey { get; private set; }
    public bool HasRelic { get; private set; }

    private bool gameEnded;
    private string endMessage = "";
    private string statusMessage =
        "Find the key, take the relic, then reach the exit.";

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    public void CollectKey()
    {
        HasKey = true;
        statusMessage = "Key found. Now find the Sun Relic!";
    }

    public bool CollectRelic()
    {
        if (!HasKey)
        {
            statusMessage = "Find the key before taking the relic.";
            return false;
        }

        HasRelic = true;
        statusMessage = "Relic collected. Reach the exit!";
        return true;
    }

    public void TryEscape()
    {
        if (HasRelic)
            WinGame();
        else
            statusMessage = "You need the Sun Relic before escaping.";
    }

    public void WinGame()
    {
        EndGame("YOU ESCAPED THE TEMPLE!");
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
    }

    private void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = gameEnded ? 28 : 18;
        style.alignment = TextAnchor.MiddleCenter;

        if (gameEnded)
        {
            GUI.Box(
                new Rect(Screen.width / 2 - 220, Screen.height / 2 - 60, 440, 120),
                endMessage + "\nStop and replay to try again.",
                style
            );
        }
        else
        {
            GUI.Box(new Rect(20, 20, 520, 50), statusMessage, style);
        }
    }
}