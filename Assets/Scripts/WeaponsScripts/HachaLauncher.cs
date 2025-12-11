using UnityEngine;
using System.Collections;

public class HachaLauncher : MonoBehaviour
{
    [Header("Nivel")]
    [Range(1, 10)] public int level = 1;

    [Header("Configuración")]
    public GameObject hachaPrefab;
    public int baseDamage = 10;
    public float baseCooldown = 2.0f; 

    private float timer;

    void Update()
    {
        float currentCooldown = Mathf.Max(0.1f, baseCooldown - (level * 0.1f));

        timer += Time.deltaTime;
        if (timer >= currentCooldown)
        {
            Disparar();
            timer = 0;
        }
    }

    void Disparar()
    {
        if (hachaPrefab != null)
        {
            GameObject hacha = Instantiate(hachaPrefab, transform.position + Vector3.up, transform.rotation);
            
            var scriptHacha = hacha.GetComponent<Hacha>();
            if (scriptHacha != null)
            {
                int dañoCalculado = baseDamage * level;
                int rebotes = level - 1; 

                scriptHacha.Setup(dañoCalculado, rebotes);
            }
        }
    }
    public void LevelUp()
    {
        level++;
        Debug.Log("Hacha subida a Nivel " + level);
    }
}