using TMPro;
using UnityEngine;

public class Win : MonoBehaviour
{
    [SerializeField] GameObject winPanel;



    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) winPanel.SetActive(true);
    }
}
