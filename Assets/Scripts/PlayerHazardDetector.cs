using UnityEngine;

// Lives on the player. Tells the GameManager when we touch
// anything tagged "Hazard" or "Door", and picks up anything tagged "Key".
public class PlayerHazardDetector : MonoBehaviour
{
    private GameManager gameManager;

    // Runs once at the start: find the GameManager in the scene.
    private void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();
    }

    // Called when we overlap a collider that has "Is Trigger" ticked.
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Hazard")) gameManager.GameOver();

        if (other.CompareTag("Key"))
        {
            gameManager.CollectKey();
            // Remove the key from the scene so it can't be collected twice.
            Destroy(other.gameObject);
        }

        if (other.CompareTag("Door")) gameManager.TryOpenDoor();
    }

    // Called when we bump into a solid collider (Is Trigger not ticked).
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Hazard")) gameManager.GameOver();
        if (collision.gameObject.CompareTag("Door")) gameManager.TryOpenDoor();
    }
}
