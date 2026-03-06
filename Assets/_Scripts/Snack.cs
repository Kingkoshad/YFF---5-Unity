using UnityEngine;

public class Snack : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController player = collision.GetComponent<PlayerController>();

        if (player != null)
        {
            player.RefillPower();   // ← NO ARGUMENTS
            Destroy(gameObject);
        }
    }
}
