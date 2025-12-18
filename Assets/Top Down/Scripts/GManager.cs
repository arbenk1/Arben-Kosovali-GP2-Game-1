using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
public class GManager : MonoBehaviour
{
    public float maxEnergy = 10f;
    public float energyDrainRate = 1f;
    private float currentEnergy;
    
    public int score = 0;
    public static int finalScore;
    public TMP_Text scoreText;
    public Slider energySlider;

    public PlayerMovementv2 Player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentEnergy = maxEnergy;
        UpdateUI();
    }

    // Update is called once per frame
    void Update()
    {
        HandleEnergy();
    }

    void HandleEnergy()
    {
        currentEnergy -= energyDrainRate * Time.deltaTime;

        if (currentEnergy <= 0)
        {
            currentEnergy = 0;
            Player.hasEnergy = false;
            GameOver();
        }
        else
        {
            Player.hasEnergy = true;
        }

        UpdateUI();
    }

    public void AddEnergy(float amount)
    {
        currentEnergy = Mathf.Clamp(currentEnergy + amount, 0, maxEnergy);
        UpdateUI();
    }

    public void AddScore(int amount)
    {
        score += amount;
        finalScore = score;
        UpdateUI();
    }

    void UpdateUI()
    {
        scoreText.text = "Score: " + score;
        energySlider.value = currentEnergy / maxEnergy;
    }

    void GameOver()
    {
        SceneManager.LoadScene("Game Over");
        Time.timeScale = 0f;
    }

    public void WinScreen()
    {
        SceneManager.LoadScene("You Win");
    }
}
