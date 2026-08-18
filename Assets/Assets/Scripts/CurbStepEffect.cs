using System.Collections;
using UnityEngine;

public class CurbStepEffect : MonoBehaviour
{
    [SerializeField] private Transform spriteTransform; 

    [Header("Configuración del Bordillo")]
    [SerializeField] private float stepHeight = 0.2f;   
    [SerializeField] private float jumpDuration = 0.15f; 

    private bool isOnSidewalk = false; 
    private Coroutine stepCoroutine;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Sidewalk") && !isOnSidewalk)
        {
            isOnSidewalk = true;
            TriggerStepAnimation(stepHeight); 
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
      
        if (other.CompareTag("Sidewalk") && isOnSidewalk)
        {
            isOnSidewalk = false;
            TriggerStepAnimation(0f); 
        }
    }

    private void TriggerStepAnimation(float targetY)
    {
        if (stepCoroutine != null)
        {
            StopCoroutine(stepCoroutine);
        }
        stepCoroutine = StartCoroutine(AnimateStep(targetY));
    }

    private IEnumerator AnimateStep(float targetYOffset)
    {
        Vector3 startPos = spriteTransform.localPosition;

        float peakY = Mathf.Max(startPos.y, targetYOffset) + (stepHeight * 0.5f);
        float timer = 0f;

        while (timer < jumpDuration)
        {
            timer += Time.deltaTime;
            float progress = timer / jumpDuration;

            float currentY = Mathf.Lerp(startPos.y, targetYOffset, progress) + Mathf.Sin(progress * Mathf.PI) * (stepHeight * 0.3f);

            spriteTransform.localPosition = new Vector3(startPos.x, currentY, startPos.z);
            yield return null;
        }

        spriteTransform.localPosition = new Vector3(startPos.x, targetYOffset, startPos.z);
    }
}