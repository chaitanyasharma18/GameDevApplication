using UnityEngine;

// Moves an object back and forth along the X axis, starting from where
// it was placed in the scene and going `distance` units to the right.
public class PatrolHazard : MonoBehaviour
{
    // How far to travel from the start point, in units.
    public float distance = 3f;

    // How fast to move, in units per second.
    public float speed = 2f;

    private Vector3 startPosition;

    // Runs once before the first frame: remember where we started.
    private void Start()
    {
        startPosition = transform.position;
    }

    // Runs every frame: work out how far along the path we should be.
    private void Update()
    {
        // PingPong counts up from 0 to `distance`, then back down to 0, forever.
        float offset = Mathf.PingPong(Time.time * speed, distance);
        transform.position = startPosition + Vector3.right * offset;
    }
}
