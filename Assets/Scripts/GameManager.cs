using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Handles game over: freezes the game, shows a message,
// and reloads the scene when the player presses R.
// Also counts the keys the player has collected.
public class GameManager : MonoBehaviour
{
    private bool isGameOver;
    private int keysCollected;
    private int totalKeys;

    // Runs once at the start: count how many keys are in the scene.
    private void Start()
    {
        totalKeys = GameObject.FindGameObjectsWithTag("Key").Length;
    }

    // Other scripts call this when the player picks up a key.
    public void CollectKey()
    {
        keysCollected++;
    }

    // Other scripts call this when the player loses.
    public void GameOver()
    {
        // Ignore extra calls if we already lost.
        if (isGameOver) return;

        isGameOver = true;
        // 0 = time stands still, so physics and movement stop.
        Time.timeScale = 0f;
    }

    // Update still runs while time is frozen, so we can listen for R.
    private void Update()
    {
        if (isGameOver && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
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

    // Draws simple on-screen text without needing a Canvas.
    private void OnGUI()
    {
        // Key counter in the top-left corner, always visible.
        GUIStyle counterStyle = new GUIStyle(GUI.skin.label) { fontSize = 32 };
        GUI.Label(new Rect(20, 20, 400, 50), "Keys: " + keysCollected + " / " + totalKeys, counterStyle);

        if (!isGameOver) return;

        GUIStyle style = new GUIStyle(GUI.skin.label)
        {
            fontSize = 48,
            alignment = TextAnchor.MiddleCenter
        };
        GUI.Label(new Rect(0, 0, Screen.width, Screen.height), "GAME OVER\nPress R to restart", style);
    }
}
