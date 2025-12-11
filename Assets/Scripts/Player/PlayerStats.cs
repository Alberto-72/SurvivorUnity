using UnityEngine;
using UnityEngine.UI;

public class PlayerStats : MonoBehaviour
{
    [Header("Configuración UI")]
    public Slider healthSlider;
    public Slider xpSlider;
    [SerializeField] private GameObject GameOverPanel;

    [Header("Estadísticas Base")]
    public int maxHealth = 100;
    private int currentHealth;
    
    [Header("Nivel y Experiencia")]
    public int currentLevel = 1;
    public int currentXP = 0;
    public int xpToNextLevel = 100; 
    private bool estaVivo;

    private void Awake() 
    {
        currentHealth = maxHealth;
        estaVivo = true;
    }

    void Start()
    {
        healthSlider.maxValue = maxHealth;
        healthSlider.value = currentHealth;

        xpSlider.maxValue = xpToNextLevel;
        xpSlider.value = currentXP;

    }

    public void RecibirDmg(int dmg)
    {
        if (!estaVivo) return;

        currentHealth -= dmg;

        healthSlider.value = currentHealth; // Actualiza barra de vida
                                // Tiempo - Fuerza
        CameraShake.Instance.Shake(0.2f, 0.3f); // Sacude camara

        if (currentHealth <= 0)
        {
            estaVivo = false;
            Morir();
        }
    }

    private void Morir()
    {
        Time.timeScale = 0f; 
        if (GameOverPanel != null)
        {
            GameOverPanel.SetActive(true);
        }
    }

    void LevelUp()
    {
        currentLevel++;
        currentXP -= xpToNextLevel;
        
        xpToNextLevel = Mathf.RoundToInt(xpToNextLevel * 1.2f); 

        xpSlider.maxValue = xpToNextLevel;
        xpSlider.value = currentXP;       
    }

    public void GainExperience(int amount) 
    {
        currentXP += amount;
        while (currentXP >= xpToNextLevel)
        {
            LevelUp();
        }
        xpSlider.value = currentXP;
    }

    
}