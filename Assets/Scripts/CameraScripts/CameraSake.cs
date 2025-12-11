using UnityEngine;
using System.Collections;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance; // Hace como si fuera una variable universal

    private Vector3 originalLocalPos;

    void Awake()
    {
        Instance = this;
        originalLocalPos = transform.localPosition;
    }

    public void Shake(float duration, float magnitude)
    {
        StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    private IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        float tiempoPasado = 0.0f;

        while (tiempoPasado < duration)
        {
            Vector3 randomPoint = Random.insideUnitSphere * magnitude;

            transform.localPosition = new Vector3(originalLocalPos.x + randomPoint.x, originalLocalPos.y + randomPoint.y, originalLocalPos.z);

            tiempoPasado += Time.deltaTime;

            yield return null; 
        }

        transform.localPosition = originalLocalPos;
    }
}