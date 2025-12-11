using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public GameObject player;
    private Vector3 offset;
    private Controles controles;
    
    void Awake()
    {
        controles = new Controles();
    }

    private void OnEnable()
    {
        controles.Enable();
    }

    private void OnDisable()
    {
        controles.Disable();
    }

    void Start()
    {
        offset = transform.position - player.transform.position;
        Debug.Log("start");
    }

    private void LateUpdate()
    {
        transform.position = player.transform.position + offset;
        
    }

}