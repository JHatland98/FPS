using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
     // How much damage the player can take before it dies.
    public float hitPoints = 100f;

    [SerializeField] float maxHitPoints = 100f;


    public void TakeDamage(float damage)
    {
        hitPoints -= damage;


        if (hitPoints <= 0)
        {
            Die();
        }
    }

       public void Heal(float healingAmount)
    {
        hitPoints += healingAmount;

        if (hitPoints > maxHitPoints)
        {
            hitPoints = maxHitPoints;
        }
    }
    
    void Die()
    {
        print("Player died!");
        SceneManager.LoadScene("GameOver");
    }
}