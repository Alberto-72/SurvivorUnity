using UnityEngine;

public class FrostZoneLauncher : MonoBehaviour
{
    [Header("Nivel")]
    [Range(1, 10)] public int level = 1; 

    [Header("Configuración")]
    public GameObject frostZonePrefab;
    public int baseDamage = 2;
    public float baseTickRate = 1.0f;

    private GameObject currentZoneObj;
    private FrostZone currentZoneScript;
    private int lastLevel = 0;

    public GameObject Player;

    void Start()
    {

        if (frostZonePrefab != null)
        {   
            Vector3 offsetSuelo = new Vector3(0, 1.0f, 0);
            currentZoneObj = Instantiate(frostZonePrefab, transform.position, Quaternion.identity);
            currentZoneObj.transform.position = Player.transform.position- offsetSuelo;

            currentZoneScript = currentZoneObj.GetComponent<FrostZone>();
            
            ActualizarStats();
        }
    }

    void Update()
    {
        if (level != lastLevel)
        {
            ActualizarStats();
            lastLevel = level;
        }
    }
    public void LevelUp()
    {
        level++;
        ActualizarStats();
    }

    void ActualizarStats()
    {
        if (currentZoneScript == null) return;

        int nuevoDaño = baseDamage * Mathf.RoundToInt(level*0.25f);
        float nuevaFrecuencia = Mathf.Max(0.1f, baseTickRate - (level * 0.05f));
        float factorSlow = Mathf.Clamp(0.5f - (level * 0.04f), 0.1f, 0.9f);

        float escala = 1f + (level * 0.2f);
        currentZoneObj.transform.localScale = new Vector3(5 * escala, 0.1f, 5 * escala);

        currentZoneScript.Setup(nuevoDaño, nuevaFrecuencia, factorSlow);
    }
}