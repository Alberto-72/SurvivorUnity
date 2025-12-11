using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class RayoDeEnergia : MonoBehaviour
{
    [Header("Configuración del Rayo")]
    public float tiempoVida = 3.0f;         
    [Header("Configuración de Daño")]
    public float damageInterval = 0.05f; 
    public int damage = 25 ; 

    private Transform playerTransform;
    void Start()
    {
        Destroy(gameObject, tiempoVida);
        
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }
    
    void Update()
    {
        if (playerTransform != null)
        {
            
            transform.position = playerTransform.position;
            transform.rotation = playerTransform.rotation;
        }
    }

    
    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Enemy"))
        {
            Debug.Log("ENTRE RAYO");
            EnemyController enemy = other.GetComponent<EnemyController>();
            if (enemy != null)
            {
                enemy.Recibirdano(damage);
            }
        }
    }
}