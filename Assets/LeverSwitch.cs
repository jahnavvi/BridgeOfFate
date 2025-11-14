using UnityEngine;
using UnityEngine.Events;

public class LeverSwitch : MonoBehaviour
{
    public UnityEvent OnEvent;
    public UnityEvent OffEvent;

    [SerializeField] bool isOn = true;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isOn = !isOn;
            if (isOn)
                OnEvent?.Invoke();
            else
                OffEvent?.Invoke();

        }
    }
}
