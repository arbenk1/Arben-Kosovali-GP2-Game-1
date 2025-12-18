using UnityEngine;
using TMPro;
using System.Collections;   
using UnityEngine.SceneManagement;

public class WinScript : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            FindObjectOfType<GManager>().WinScreen();
        }
    }
}
