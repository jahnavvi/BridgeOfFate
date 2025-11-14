using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Summon Platform")]
public class SummonAbility : AbilityData
{
    public GameObject platformPrefab;
    public float spawnOffsetY = 1.5f;

    protected override void Activate(GameObject player)
    {
        Vector3 spawnPos = player.transform.position + Vector3.down * spawnOffsetY;
        Instantiate(platformPrefab, spawnPos, Quaternion.identity);
    }
}
