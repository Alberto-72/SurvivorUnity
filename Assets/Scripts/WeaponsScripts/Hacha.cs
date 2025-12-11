using UnityEngine;
using System.Collections;

public class Hacha : MonoBehaviour
{
    [Header("Datos del Hacha")]
    public float speed = 15f;
    public float rangoMaximo = 10f;
    public int damage = 25;
    public float velocidadRotacion = 800f;

    public int rebotesPendientes = 0; 

    private Transform player; 
    private Vector3 posicionInicial;
    private Vector3 direccionVuelo; 

    public void Setup(int daño, int rebotes)
    {
        this.damage = daño;
        this.rebotesPendientes = rebotes;
    }

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;

        IniciarVuelo();
    }

    void IniciarVuelo()
    {
        posicionInicial = transform.position;

        direccionVuelo = (player != null) ? player.forward : transform.forward;
        
        StopAllCoroutines();
        StartCoroutine(RutinaVuelo());
    }

    void Update()
    {
        transform.Rotate(Vector3.up * velocidadRotacion * Time.deltaTime);
    }

    IEnumerator RutinaVuelo()
    {
        while (Vector3.Distance(posicionInicial, transform.position) < rangoMaximo)
        {
            transform.position += direccionVuelo * speed * Time.deltaTime;
            yield return null; 
        }

        while (player != null)
        {
            transform.position = Vector3.MoveTowards(transform.position, player.position, speed * Time.deltaTime);

            if (Vector3.Distance(transform.position, player.position) < 0.5f)
            {
                if (rebotesPendientes > 0)
                {
                    rebotesPendientes--; 
                    IniciarVuelo();      
                }
                else
                {
                    Destroy(gameObject); 
                }
                yield break; 
            }
            yield return null;
        }
        
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other) 
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyController enemy = other.GetComponent<EnemyController>();
            if (enemy != null) enemy.Recibirdano(damage);
        }
    }
}