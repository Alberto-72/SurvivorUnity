using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class FrostZone : MonoBehaviour
{
    private int damage;
    private float tickRate;
    private float slowFactor;

    private List<EnemyController> enemiesInRange = new List<EnemyController>();
    private float timer;
    public GameObject Player;
    Vector3 offsetSuelo = new Vector3(0, 1.0f, 0);

    public void Setup(int dmg, float rate, float slow)
    {
        this.damage = dmg;
        this.tickRate = rate;
        this.slowFactor = slow;
        
        ReaplicarSlow();
    }

    void Start()
    {
        if (Player == null)
        {
            Player = GameObject.FindGameObjectWithTag("Player");
        }
    }

    void Update()
    {
        transform.position = Player.transform.position-offsetSuelo;
        timer += Time.deltaTime;
        if (timer >= tickRate)
        {
            HacerDañoArea();
            timer = 0;
        }
        
    }

    void HacerDañoArea()
    {
        for (int i = enemiesInRange.Count - 1; i >= 0; i--)
        {
            if (enemiesInRange[i] != null)
                enemiesInRange[i].Recibirdano(damage);
            else
                enemiesInRange.RemoveAt(i);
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
                enemy.ModificarVelocidad(slowFactor);
            }
        }
    }

    private void OnTriggerExit(Collider other) 
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyController enemy = other.GetComponent<EnemyController>();
            if (enemy != null)
            {
                enemiesInRange.Remove(enemy);
                enemy.ModificarVelocidad(1f); 
            }
        }
    }

    void ReaplicarSlow()
    {
        foreach (var enemy in enemiesInRange)
        {
            if (enemy != null) enemy.ModificarVelocidad(slowFactor);
        }
    }
}