using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    public float speed = 2f;       // movement speed
    public float distance = 3f;    // movement distance

    private Vector3 startPos;
    private float randomOffset;    // random starting point

    void Start()
    {
        startPos = transform.position;
        // Random offset between 0 and distance to desync movement
        randomOffset = Random.Range(0f, distance);
    }

    void Update()
    {
        // Add random offset to Time.time so obstacles move out of sync
        float movement = Mathf.PingPong(Time.time * speed + randomOffset, distance) - (distance / 2);
        transform.position = startPos + new Vector3(movement, 0, 0);
    }
}
