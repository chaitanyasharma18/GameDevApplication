using UnityEngine;
using UnityEngine.InputSystem;

// Moves the player in 8 directions (WASD, arrow keys, or a gamepad stick)
// using the "Move" action from Assets/Settings/InputSystem_Actions.
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    // Units per second. Editable in the Inspector.
    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody2D rb;
    private InputAction moveAction;
    private Vector2 moveInput;

    // Runs once when the object is created: grab the things we need.
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // Top-down game: there is no "down", so turn gravity off.
        rb.gravityScale = 0f;
        // Stop the player from spinning when it bumps into things.
        rb.freezeRotation = true;

        moveAction = InputSystem.actions.FindAction("Player/Move");
    }

    // Runs every frame: read the input.
    private void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();
    }

    // Runs on the physics timestep: apply the movement.
    private void FixedUpdate()
    {
        rb.linearVelocity = moveInput * moveSpeed;
    }
}
