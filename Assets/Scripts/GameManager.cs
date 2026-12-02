using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Handles game over: freezes the game, shows a message,
// and reloads the scene when the player presses R.
// Also counts the keys the player has collected, and lets the
// player win by reaching the door once every key is collected.
public class GameManager : MonoBehaviour
{
    // The Canvas text that shows the key count. Drag it in via the Inspector.
    public TMP_Text keyCounterText;

    private bool isGameOver;
    private bool hasWon;
    private int keysCollected;
    private int totalKeys;

    // Runs once at the start: count how many keys are in the scene.
    private void Start()
    {
        totalKeys = GameObject.FindGameObjectsWithTag("Key").Length;
        UpdateKeyCounter();
    }

    // Other scripts call this when the player picks up a key.
    public void CollectKey()
    {
        keysCollected++;
        UpdateKeyCounter();
    }

    // Writes the current count into the Canvas text.
    private void UpdateKeyCounter()
    {
        keyCounterText.text = "Keys: " + keysCollected + " / " + totalKeys;
    }

    // Other scripts call this when the player touches the door.
    // Only wins if every key has been collected; otherwise does nothing.
    public void TryOpenDoor()
    {
        if (isGameOver || hasWon) return;
        if (keysCollected < totalKeys) return;

        hasWon = true;
        Time.timeScale = 0f;
    }

    // Other scripts call this when the player loses.
    public void GameOver()
    {
        // Ignore extra calls if the game has already ended.
        if (isGameOver || hasWon) return;

        isGameOver = true;
        // 0 = time stands still, so physics and movement stop.
        Time.timeScale = 0f;
    }

    // Update still runs while time is frozen, so we can listen for R.
    private void Update()
    {
        if ((isGameOver || hasWon) && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            Restart();
        }
    }

    private void Restart()
    {
        // timeScale survives a scene reload, so unfreeze first.
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Draws the end-of-game message without needing a Canvas.
    private void OnGUI()
    {
        if (!isGameOver && !hasWon) return;

        GUIStyle style = new GUIStyle(GUI.skin.label)
        {
            fontSize = 48,
            alignment = TextAnchor.MiddleCenter
        };
        string message = hasWon ? "YOU WIN!" : "GAME OVER";
        GUI.Label(new Rect(0, 0, Screen.width, Screen.height), message + "\nPress R to restart", style);
    }
}
