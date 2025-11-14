using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotatingObst : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float rotationSpeed = 200f; // degrees per second
    public Vector3 rotationAxis = Vector3.forward; // default spin like a fan

    void Update()
    {
        transform.Rotate(rotationAxis * rotationSpeed * Time.deltaTime);
    }
}