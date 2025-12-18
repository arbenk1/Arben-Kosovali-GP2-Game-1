using UnityEngine;

public class EnergyScript : MonoBehaviour
{
    public float energyValue = 3f;

    public int scoreValue = 1;

    public AudioSource AS;
    public AudioClip energySound;
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            FindObjectOfType<GManager>().AddEnergy(energyValue);
            FindObjectOfType<GManager>().AddScore(scoreValue);
            AS.PlayOneShot(energySound);
            Destroy(gameObject);
        }
    }
}
