using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelGoal : MonoBehaviour
{
    public int requiredFragments = 3;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && DarknessFragment.collected >= requiredFragments)
        {
            Debug.Log("Level Completed!");
            // SceneManager.LoadScene("NextLevel");
        }
    }
}
