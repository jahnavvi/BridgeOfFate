using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Dash")]
public class DashAbility : AbilityData
{
    public float dashForce = 12f;

    protected override void Activate(GameObject player)
    {
        var rb = player.GetComponent<Rigidbody2D>();
        var hero = player.GetComponent<PrototypeHeroDemo>();

        Vector2 dir = new Vector2(hero.GetDirection(), 0);
        rb.linearVelocity = dir * dashForce;

        // Disable normal movement briefly
        hero.StartCoroutine(DisableMovement(hero, duration));
    }

    IEnumerator DisableMovement(PrototypeHeroDemo hero, float duration)
    {
        DashEffect dashEffect = hero.GetComponent<DashEffect>();
        dashEffect?.Active();
        hero.enabled = false;
        yield return new WaitForSeconds(duration);
        hero.enabled = true;
        dashEffect?.Deactive();

    }


}
