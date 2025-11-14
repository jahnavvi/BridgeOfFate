using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Shield")]
public class ShieldAbility : AbilityData
{
    public Color shieldColor = Color.cyan;

    protected override void Activate(GameObject player)
    {
        var sr = player.GetComponent<SpriteRenderer>();
        sr.color = shieldColor;
        player.GetComponent<ShadowOnlyPlayer>().SetInvincible(true);
    }

    public override void UpdateAbility(GameObject player)
    {
        if (!IsActive)
        {
            var sr = player.GetComponent<SpriteRenderer>();
            sr.color = Color.white;
            player.GetComponent<ShadowOnlyPlayer>().SetInvincible(false);
        }
    }
}
