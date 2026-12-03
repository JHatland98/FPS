using UnityEngine;
using UnityEngine.SceneManagement;

public class TreasurePickUp : MonoBehaviour
{
    public AudioClip pickupSound;
   

    private static int objectsCollected = 0;
    private static AudioClip sound;
    private static string sceneToLoad;

    private void Start()
    {
        sound = pickupSound;
      
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            objectsCollected++;

            // Play pickup sound
            if (pickupSound != null)
            {
                AudioSource.PlayClipAtPoint(pickupSound, transform.position);
            }

            // Remove picked-up object
            Destroy(gameObject);

            // Load next scene after 3 pickups
            if (objectsCollected >= 3)
            {
                objectsCollected = 0;
                SceneManager.LoadScene(3);
            }
        }
    }
}