using UnityEngine;

public class SlashAtaque : MonoBehaviour
{
    [Header("Datos del Rayo")]
    public float tiempoVida = 0.2f;
    public int damage = 25;
    
    [Header("Configuración de Posición")]
    public Vector3 offset = new Vector3(0f, 0.8f, 3f); 

    [Header("Rotación de Ajuste")]
    public Vector3 ajusteRotacion = new Vector3(90f, 0f, 0f); 

    private Transform playerTransform;
    private GameObject player; 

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

    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Enemy"))
        {
            Debug.Log("ENTRE Slash");
            EnemyController enemy = other.GetComponent<EnemyController>();
            if (enemy != null)
            {
                enemy.Recibirdano(damage);
            }
        }
    }
}
