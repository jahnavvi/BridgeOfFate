using UnityEngine;

public class DashEffect : MonoBehaviour
{
    [SerializeField] GameObject dashEffect;

    void Start()
    {
        Deactive();
    }
    public void Active() => dashEffect.SetActive(true);
    public void Deactive() => dashEffect.SetActive(false);

}
