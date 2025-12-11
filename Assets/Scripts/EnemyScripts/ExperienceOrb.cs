using UnityEngine;

public class ExperienceOrb : MonoBehaviour
{
    public int xpValue = 10;
    private float lifeTime = 8f; 

    void Start(){
        Destroy(gameObject, lifeTime);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerStats player = other.GetComponent<PlayerStats>();
            
            if (player != null)
            {
                player.GainExperience(xpValue);
                Destroy(gameObject);
            }
        }
    }
}