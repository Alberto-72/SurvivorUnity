using UnityEngine;

public class MovimientoJugador : MonoBehaviour
{
    ///////////////////////////////////// VARIABLES /////////////////////////////////
    private bool puedeMoverse = true;
    private float velocidadMovimiento = 5f;
    private Vector2 direccionPlana;

    public Controles control;

    ///////////////////////////////////// FUNCIONES UNITY /////////////////////////////////

    private void Awake()
    {
        control = new Controles();
    }

    private void OnEnable()
    {
        control.Enable();
    }
    
    private void OnDisable()
    {
        control.Disable();
    }
    void Start()
    {

    }

    void Update()
    {
     if (puedeMoverse)
        {
            direccionPlana = control.Player.Move.ReadValue<Vector2>();
            Vector3 direccionMovimiento = new Vector3(direccionPlana.x, 0f, direccionPlana.y);
            direccionMovimiento.Normalize();

            transform.position += direccionMovimiento * velocidadMovimiento * Time.deltaTime;

            Quaternion rotacionDeseada = Quaternion.LookRotation(direccionMovimiento, Vector3.up);

                float velocidadRotacion = 10f; 
                transform.rotation = Quaternion.Slerp(transform.rotation, rotacionDeseada, Time.deltaTime * velocidadRotacion);
        }
    }
    ///////////////////////////////////// FUNCIONES PROPIAS /////////////////////////////////
    
}
