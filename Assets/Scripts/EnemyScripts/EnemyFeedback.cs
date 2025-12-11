using UnityEngine;
using System.Collections;

public class EnemyFeedback : MonoBehaviour
{
    [Header("Arrastra aquí el objeto visual del enemigo")]
    public Renderer enemyRenderer;

    public Color flashColor = Color.black; 
    public float duration = 0.1f;

    private Color originalColor;

    void Awake()
    {
        if (enemyRenderer != null)
        {
            originalColor = enemyRenderer.material.color;
        }
    }

    public void PlayHitFeedback()
    {
        if (enemyRenderer != null)
        {
            StartCoroutine(FlashRoutine());
        }
    }

    IEnumerator FlashRoutine()
    {
        enemyRenderer.material.color = flashColor;
        yield return new WaitForSeconds(duration);
        enemyRenderer.material.color = originalColor;
    }
}