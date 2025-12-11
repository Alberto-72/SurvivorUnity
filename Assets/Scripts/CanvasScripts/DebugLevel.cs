using UnityEngine;
using UnityEngine.InputSystem;

public class DebugLevel : MonoBehaviour
{
    public HachaLauncher hachaLauncher;       // Arma 1
    public EscudoOrbital escudoScript;        // Arma 2
    public FrostZoneLauncher frostLauncher;   // Arma 3

    private Controles control;

    private void Awake()
    {
        control = new Controles();
    }

    void Start()
    {
        hachaLauncher.enabled = true;
        escudoScript.enabled = false;
        frostLauncher.enabled = false;
    }

    private void OnEnable()
    {
        control.Enable();
        control.Weapons.Weapon1.performed += ctx => GestionarArma1();
        control.Weapons.Weapon2.performed += ctx => GestionarArma2();
        control.Weapons.Weapon3.performed += ctx => GestionarArma3();
    }
    
    private void OnDisable()
    {
        control.Weapons.Weapon1.performed -= ctx => GestionarArma1();
        control.Weapons.Weapon2.performed -= ctx => GestionarArma2();   
        control.Weapons.Weapon3.performed -= ctx => GestionarArma3();

        control.Disable();
    }


    private void GestionarArma1() 
    {
        if (hachaLauncher == null) return;

        if (hachaLauncher.enabled == false)
        {
            hachaLauncher.enabled = true; 
        }
        else
        {
            hachaLauncher.LevelUp();
        }
    }

    private void GestionarArma2() 
    {
        if (escudoScript == null) return;

        if (escudoScript.enabled == false)
        {
            escudoScript.enabled = true;
        }
        else
        {
            escudoScript.level++; 
        }
    }

    private void GestionarArma3() 
    {
        if (frostLauncher == null) return;

        if (frostLauncher.enabled == false)
        {
            frostLauncher.enabled = true; 
        }
        else
        {
            frostLauncher.LevelUp(); 
        }
    }
}