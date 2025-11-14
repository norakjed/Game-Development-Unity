using UnityEngine;

public class ForwardBackwardObstacle : MonoBehaviour
{
    [Header("Movement Settings")]
    public Vector3 moveDirection = Vector3.forward; // Movement direction
    public float moveDistance = 5f;                 // How far it moves
    public float moveSpeed = 2f;                    // How fast it moves

    private Vector3 startPos;
    private float randomOffset;

    void Start()
    {
        startPos = transform.position;
        randomOffset = Random.Range(0f, 10f); // Randomize movement phase so they don’t sync
    }

    void Update()
    {
        // PingPong creates a back-and-forth movement
        float movement = Mathf.PingPong((Time.time + randomOffset) * moveSpeed, moveDistance);

        // Move between start position and forward direction
        transform.position = startPos + moveDirection.normalized * (movement - (moveDistance / 2));
    }
}
