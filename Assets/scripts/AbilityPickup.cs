using UnityEngine;

public class AbilityPickup : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GravityAbility2D ability = other.GetComponent<GravityAbility2D>();
            if (ability != null)
            {
                ability.UnlockAbility();
            }

            Destroy(gameObject);
        }
    }
}
