using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class Rayo : MonoBehaviour
{
    [Header("Datos del Rayo")]
    public float tiempoVida = 2f;
    
    [Header("Configuración de Posición")]
    public Vector3 offset = new Vector3(0f, 0.8f, 3f); 

    [Header("Rotación de Ajuste")]
    public Vector3 ajusteRotacion = new Vector3(90f, 0f, 0f); 
    
    [Header("Configuración de Daño por Tiempo (DoT)")]
    public float damageInterval = 0.25f; 
    public int damagePerTick = 25; 

    private Transform playerTransform;
    private GameObject player; 
    
    private List<EnemyController> enemiesInRange = new List<EnemyController>();

    void Start()
    {
        Destroy(gameObject, tiempoVida);
        
        player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    void Update()
    {
        if (playerTransform != null)
        {
            Quaternion rotacionMovimiento = playerTransform.rotation;
            
            Quaternion rotacionAjuste = Quaternion.Euler(ajusteRotacion);
            transform.rotation = rotacionMovimiento * rotacionAjuste;
            
            Vector3 desplazamientoHorizontal = new Vector3(offset.x, 0f, offset.z);
            Vector3 offsetRotado = rotacionMovimiento * desplazamientoHorizontal;
            
            transform.position = playerTransform.position + offsetRotado;
        }
    }

    private void OnTriggerEnter(Collider other) 
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyController enemy = other.GetComponent<EnemyController>();
            if (enemy != null && !enemiesInRange.Contains(enemy))
            {
                enemiesInRange.Add(enemy);

                StartCoroutine(ApplyDamageOverTime(enemy));
                Debug.Log("ENTRE RAYO: Inicio DoT en " + other.name);
            }
        }
    }

    private void OnTriggerExit(Collider other) 
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyController enemy = other.GetComponent<EnemyController>();
            if (enemy != null && enemiesInRange.Contains(enemy))
            {
 
                enemiesInRange.Remove(enemy);
                Debug.Log("SALI RAYO: Detengo DoT en " + other.name);
            }
        }
    }
    
    private IEnumerator ApplyDamageOverTime(EnemyController enemy)
    {
        if (enemy != null)
        {
            enemy.Recibirdano(damagePerTick);
        }

        while (enemy != null && enemiesInRange.Contains(enemy))
        {
            yield return new WaitForSeconds(damageInterval);
            
            if (enemy != null && enemiesInRange.Contains(enemy))
            {
                enemy.Recibirdano(damagePerTick);
            }
        }

    }
}