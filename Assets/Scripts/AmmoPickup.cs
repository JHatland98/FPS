using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    [SerializeField] int ammoAmount = 5;
    [SerializeField] AmmoType ammoType;

    [SerializeField] private AudioClip pickupSound;

    [SerializeField] private AudioClip fullAmmoSound;

    [SerializeField] int ammoThreshold = 10;

    // Runs when something enters this object's trigger collider.
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Ammo ammo = other.GetComponentInParent<Ammo>();
            if (ammo == null)
            {
                return;
            }
            // Check how much ammo the player currently has
            if (ammo.GetCurrentAmmo(ammoType) >= ammoThreshold)
            {
                AudioSource.PlayClipAtPoint(fullAmmoSound, transform.position);
            }
            else
            {
                AudioSource.PlayClipAtPoint(pickupSound, transform.position);
            }
            ammo.IncreaseCurrentAmmo(ammoType, ammoAmount);
            // Remove the pickup so it can only be collected once.
            Destroy(gameObject);
        }
    }
}
