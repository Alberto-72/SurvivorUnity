using UnityEngine;

public class EnemyController : MonoBehaviour
{
    /// ////////////////////////////////// Variables ///////////////////////

    [Header("Configuracion Enemy")]
    private GameObject player;
    public EnemyStats Stats;
   
    [Header("Botín")]
    public GameObject orbeVerdePrefab; 
    public GameObject orbeAzulPrefab;
    public GameObject orbeDoradoPrefab;

    [Header("Estadisticas Enemy")]

    private int maxHP;
    private int currentHP;
    private int damage;
    private int defense;
    private float speed;

    private EnemyFeedback feedbackVisual; // Cambio de color
    
    /// /////////////////////////////////// Funciones Unity ///////////////////////////////

    void Awake()
    {
        maxHP = Stats.MaxHP;
        currentHP = maxHP;
        damage = Stats.Damage;
        defense = Stats.Defense;
        speed = Stats.Speed;
        
    }
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        feedbackVisual = GetComponent<EnemyFeedback>();
    }

    void Update()
    {
        if (player != null)
        {
            //Cojo la direccion
            Vector3 direccion = player.transform.position - transform.position;
            direccion.Normalize();

            //Moverme hacia el jugador
            transform.position += direccion * speed * Time.deltaTime;

        }
    }

    public void ModVelocity(float value)
    {
        speed = Stats.Speed * value;
    }

    public void Recibirdano(int danio)
    {
        int danioFinal = danio - defense;
        if (danioFinal < 0)
        {
            danioFinal = 0;
        }
        feedbackVisual.PlayHitFeedback();
        currentHP -= danioFinal;
        if (currentHP <= 0)
        {
            Morir();
        }
    }

    private void Morir()
    {

        float probabilidad = Random.value; 

        if (probabilidad <= 0.01f) 
        {
            Instantiate(orbeDoradoPrefab, transform.position, Quaternion.identity);
        }
        else if (probabilidad <= 0.4f)
        {
            Instantiate(orbeVerdePrefab, transform.position, Quaternion.identity);
        }
        else 
        {
            Instantiate(orbeAzulPrefab, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player"))
        {
            PlayerStats player = other.GetComponent<PlayerStats>();

            if (player != null)
            {
                Debug.Log("AUCH");
                player.RecibirDmg(damage);
            }
        }
    }

    public void ModificarVelocidad(float factor)
    {
        if (Stats != null)
        {
            speed = Stats.Speed * factor;
        }
    }
}
