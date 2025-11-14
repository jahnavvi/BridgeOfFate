using UnityEngine;

public class LightInteractable : MonoBehaviour
{
    public float rotationSpeed = 100f;
    private bool playerInRange = false;

    void Update()
    {
        if (!playerInRange) return;

        if (Input.GetKey(KeyCode.E))
            transform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);

        if (Input.GetKey(KeyCode.Q))
            transform.Rotate(Vector3.back * rotationSpeed * Time.deltaTime);
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
            playerInRange = true;
    }
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
            playerInRange = false;

    }
    // void OnTriggerEnter2D(Collider2D other)
    // {
    //     if (other.CompareTag("Player"))
    //         playerInRange = true;
    // }

    // void OnTriggerExit2D(Collider2D other)
    // {
    //     if (other.CompareTag("Player"))
    // }
}
