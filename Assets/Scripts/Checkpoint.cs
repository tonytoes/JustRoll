using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private Vector3 spawnPoint;

    void Start()
    {
        // Start spawn point = player�s initial position
        spawnPoint = transform.position;
    }

    void Update()
    {
        if (transform.position.y < -20f)
        {
            Respawn();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Checkpoint"))
        {
            // Update spawn point to THIS checkpoint�s position
            spawnPoint = other.transform.position;
        }
        else if (other.CompareTag("Hazard"))
        {
            Respawn();
        }
    }

    private void Respawn()
    {
        transform.position = spawnPoint;
        // Optional: also reset velocity if your player uses Rigidbody
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}
