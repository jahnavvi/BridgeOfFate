using UnityEngine;

public class PressureButton : MonoBehaviour
{
    public GameObject targetObject;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            targetObject.SetActive(false);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            targetObject.SetActive(true);
    }
}
