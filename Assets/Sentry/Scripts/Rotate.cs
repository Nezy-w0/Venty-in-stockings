using UnityEngine;
using System.Collections;
using System;

public class Rotate : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(Checking());
    }

    IEnumerator Checking()
    {
        while (true)
        {
            yield return StartCoroutine(SmoothRotate(-70f, 1.5f));
            yield return StartCoroutine(SmoothRotate(70f, 1.5f));
            yield return StartCoroutine(SmoothRotate(70f, 1.5f));
            yield return StartCoroutine(SmoothRotate(-70f, 1.5f));
        }
    }

    IEnumerator SmoothRotate(float angle, float duration)
    {
        float startY = transform.eulerAngles.y;
        float targetY = startY + angle;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float currentY = Mathf.LerpAngle(startY, targetY, t);
            transform.eulerAngles = new Vector3(
                transform.eulerAngles.x, 
                currentY, 
                transform.eulerAngles.z
            );

            yield return null;
        }
        transform.eulerAngles = new Vector3(
            transform.eulerAngles.x, 
            targetY, 
            transform.eulerAngles.z
        );
    }
}