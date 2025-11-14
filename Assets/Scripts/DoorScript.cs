using UnityEngine;

public class DoorScript : MonoBehaviour
{
    public bool isPassable = false;
    private Rigidbody rb;
    private HingeJoint hinge;
    private bool hasOpened = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        hinge = GetComponent<HingeJoint>();

        rb.isKinematic = !isPassable;

        if (hinge)
        {
            hinge.useSpring = true;
            JointSpring spring = hinge.spring;
            spring.spring = 10f;
            spring.damper = 1f;
            spring.targetPosition = 0f;
            hinge.spring = spring;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isPassable && !hasOpened && collision.gameObject.CompareTag("Player"))
        {
            hasOpened = true;
            rb.isKinematic = false; // Unlock the door
            rb.AddForce(collision.transform.forward * 300f);
            Debug.Log($"{gameObject.name} opened!");
        }
    }
}
