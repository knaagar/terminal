using System.Collections;
using UnityEngine;

public class DoorRattle : MonoBehaviour
{
    [Header("Settings")]
    public float duration = 0.25f;
    public float shakeAmount = 0.08f;

    private Vector3 originalPos;
    private Coroutine rattleRoutine;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalPos = transform.localPosition;
    }
    public void Rattle()
    {
        if (rattleRoutine != null)
        {
            StopCoroutine(rattleRoutine);
            transform.localPosition = originalPos;
        }
        rattleRoutine = StartCoroutine(RattleCoroutine());
    }
    private IEnumerator RattleCoroutine()
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float offsetX = Random.Range(-shakeAmount, shakeAmount);
            transform.localPosition = new Vector3(originalPos.x + offsetX, originalPos.y, originalPos.z);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = originalPos;
        rattleRoutine = null;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
