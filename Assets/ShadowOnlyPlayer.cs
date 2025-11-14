using UnityEngine;
using UnityEngine.SceneManagement;

public class ShadowOnlyPlayer : MonoBehaviour
{
    [Header("Light Detection Settings")]
    public LayerMask lightLayer;
    public Vector2 lightCheckSize = new Vector2(0.5f, 0.5f); // Box size for light detection
    public Vector3 lightOffset = new Vector2(0, 0.5f); // Box size for light detection

    public Color gizmoColor = Color.yellow;

    [Header("Death Settings")]
    public GameObject deathEffect;

    public bool IsInvincible { get; private set; }
    bool restart = true;

    public void SetInvincible(bool value) => IsInvincible = value;

    void Update()
    {
        // Check if player fell out of bounds
        if (transform.position.y < -10 && restart && !IsInvincible)
        {
            restart = false;
            Die();
            return;
        }

        // Check if player is in light
        if (IsInLight() && !IsInvincible)
        {
            Die();
        }
    }

    bool IsInLight()
    {
        // BoxCast checks for any light colliders overlapping the player's detection area
        RaycastHit2D hit = Physics2D.BoxCast(transform.position + lightOffset, lightCheckSize, 0f, Vector2.zero, 0f, lightLayer);
        return hit.collider != null;
    }

    void Die()
    {
        if (deathEffect != null)
            Instantiate(deathEffect, transform.position, Quaternion.identity);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = gizmoColor;
        Gizmos.DrawWireCube(transform.position + lightOffset, lightCheckSize);
    }
}
