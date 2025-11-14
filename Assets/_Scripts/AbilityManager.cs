using UnityEngine;
using UnityEngine.UI;

public class AbilityManager : MonoBehaviour
{

    public static AbilityManager Instance { get; private set; }
    [Header("Abilities")]
    public AbilityData[] abilities;
    public int currentIndex = 0;

    [Header("UI References")]
    public Image abilityIcon;
    public Image cooldownFill;
    void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        UpdateUI();
        ReseyAbalitits();
    }

    void ReseyAbalitits()
    {
        foreach (var item in abilities)
        {
            item.ResetLastUseTime();
        }
    }
    public void SetAbality(OrderType orderType)
    {
        switch (orderType)
        {
            case OrderType.Speed:
                SwitchAbility(0);
                break;

            case OrderType.Protection:
                SwitchAbility(1);

                break;

            case OrderType.Creation:
                SwitchAbility(2);

                break;

        }
    }

    void Update()
    {
        AbilityData current = abilities[currentIndex];
        current.UpdateAbility(gameObject);

        if (Input.GetKeyDown(KeyCode.E))
            current.TryUse(gameObject);

        UpdateCooldownUI(current);
    }

    void SwitchAbility(int index)
    {
        if (index >= 0 && index < abilities.Length)
        {
            currentIndex = index;
            UpdateUI();
        }
    }

    void UpdateUI()
    {
        if (abilities[currentIndex].icon)
            abilityIcon.sprite = abilities[currentIndex].icon;
    }

    void UpdateCooldownUI(AbilityData ability)
    {
        if (ability == null || !cooldownFill) return;
        float timeSinceUse = Time.time - ability.LastUseTime;
        float remaining = Mathf.Clamp(ability.Cooldown - timeSinceUse, 0, ability.Cooldown);
        cooldownFill.fillAmount = remaining / ability.Cooldown;

    }
}
