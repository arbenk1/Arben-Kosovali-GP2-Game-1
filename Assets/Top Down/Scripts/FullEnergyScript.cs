using UnityEngine;

public class FullEnergyScript : MonoBehaviour
{
    public float energyValue = 10f;

    public int scoreValue = 2;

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
