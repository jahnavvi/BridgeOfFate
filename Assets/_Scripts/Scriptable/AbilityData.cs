using UnityEngine;

public abstract class AbilityData : ScriptableObject
{
    [Header("General Settings")]
    public string abilityName;
    public Sprite icon;
    public float cooldown = 3f;
    public float duration = 1f;

    protected float lastUseTime = 0;

    public bool IsOnCooldown => Time.time < lastUseTime + cooldown;
    public bool IsActive => Time.time < lastUseTime + duration;

    // ✅ Safe read-only access
    public float LastUseTime => lastUseTime;
    public float Cooldown => cooldown;

    public void ResetLastUseTime() => lastUseTime = 0;
    public void TryUse(GameObject player)
    {
        // Debug.Log("Try USe");
        // Debug.Log(Time.time + " : " + lastUseTime + " : " + IsOnCooldown);
        if (!IsOnCooldown)
        {
            // Debug.Log("USe");.

            Activate(player);
            lastUseTime = Time.time;
        }
    }

    public virtual void UpdateAbility(GameObject player) { }
    protected abstract void Activate(GameObject player);
}
