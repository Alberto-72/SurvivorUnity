using UnityEngine;
using System.Collections.Generic;

public class EscudoOrbital : MonoBehaviour
{
    [Header("Nivel")]
    [Range(1, 10)] public int level = 1;

    [Header("Configuración Base")]
    public GameObject orbPrefab; 
    public int baseOrbs = 2;        
    public float baseSpeed = 100f;  
    public float radius = 2.5f;   
    public int baseDamage = 5;

    private List<GameObject> orbs = new List<GameObject>();
    private float currentAngle = 0f;
    private int lastLevel = 0; 

    void Start()
    {
        ActualizarEscudo();
        lastLevel = level;
    }

    void Update()
    {
        if (level != lastLevel) // Detectamos si hay cambio de nivel manual
        {
            ActualizarEscudo();
            lastLevel = level;
        }

        float currentSpeed = baseSpeed + (level * 20f); 

        currentAngle += currentSpeed * Time.deltaTime; 
        
        if (currentAngle >= 360f) currentAngle -= 360f;
        
        MoverOrbes();
    }

    void ActualizarEscudo()
    {
        foreach (GameObject orb in orbs) // Elimina los orves viejos
        {
            if (orb != null) Destroy(orb);
        }
        orbs.Clear();

        // Suma nuevos orbes en base al nivel
        int totalOrbs = baseOrbs + (level / 2); 

        // Aumenta el danio
        int currentDamage = baseDamage + Mathf.RoundToInt(level * 1.5f);

        // Crear lso orbes
        for (int i = 0; i < totalOrbs; i++)
        {
            if (orbPrefab != null)
            {
                GameObject newOrb = Instantiate(orbPrefab, transform.position, Quaternion.identity);
                
                // Configurar daño
                var damageScript = newOrb.GetComponent<OrbitDanio>(); 
                if (damageScript != null) 
                {
                    damageScript.damage = currentDamage;
                }
                
                orbs.Add(newOrb);
            }
        }
        
    }

    void MoverOrbes()
    {
        float angleStep = 360f / orbs.Count; // Espacio entre bolas

        for (int i = 0; i < orbs.Count; i++)
        {
            if (orbs[i] != null)
            {
                // Matemáticas circulares (Requisito Bloque A - Nivel Medio)
                float orbAngle = currentAngle + (angleStep * i);
                float radianes = orbAngle * Mathf.Deg2Rad;

                float x = Mathf.Cos(radianes) * radius; // pa los lados
                float z = Mathf.Sin(radianes) * radius; // pa arriba

                // Mantenemos la altura del jugador
                Vector3 offset = new Vector3(x, 0, z);
                orbs[i].transform.position = transform.position + offset;
            }
        }
    }
}