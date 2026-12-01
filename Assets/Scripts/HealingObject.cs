using UnityEngine;

public class HealingObject : MonoBehaviour
{
    [SerializeField] float healingAmount = 25f;

    [SerializeField] float maxHitPoints = 100f;

    [Header("Sound Effects")]
    [SerializeField] AudioClip healingSound;
    [SerializeField] AudioClip notHealedSound;

    private void OnTriggerEnter(Collider other)
    {
        PlayerHealth player = other.GetComponent<PlayerHealth>();

        if (player != null)
        {
            player.Heal(healingAmount);

             
            if(player.hitPoints < maxHitPoints)
            {
                 AudioSource.PlayClipAtPoint(healingSound, transform.position);
                 
                Destroy(gameObject);
                }
            else
            {
                AudioSource.PlayClipAtPoint(notHealedSound, transform.position);
            }
        }
    }
}