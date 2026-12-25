using UnityEngine;
using System;
using System.Collections;

public class CameraSS : MonoBehaviour
{
    [Header("Checkinh")]
    public float rotationSpeed = 30f;
    public float patrolAngle = 70f;
    public float pauseDuration = 1f;

    [Header("Status")]
    public bool isActive = true;

    public event Action OnPlayerSpotted;

    private bool isPlayerInZone = false;

    void Start()
    {
        StartCoroutine(Patrol());
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            isActive = !isActive;
            Debug.Log(isActive ? "Camera on" : "Camera off");
        }
    }

    IEnumerator Patrol()
    {
        while (true)
        {
            if (!isActive)
            {
                yield return null;
                continue;
            }

            yield return StartCoroutine(SmoothRotate(patrolAngle));
            yield return new WaitForSeconds(pauseDuration);

            yield return StartCoroutine(SmoothRotate(-patrolAngle));
            yield return new WaitForSeconds(pauseDuration);
        }
    }

    IEnumerator SmoothRotate(float angle)
    {
        float startY = transform.eulerAngles.y;
        float targetY = startY + angle;
        float elapsed = 0f;
        float duration = Mathf.Abs(angle) / rotationSpeed;

        while (elapsed < duration)
        {
            if (!isActive)
            {
                yield return null;
                continue;
            }

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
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

    void OnTriggerEnter(Collider other)
    {
        if (!isActive) return;

        if (other.CompareTag("Player"))
        {
            isPlayerInZone = true;
            OnPlayerSpotted?.Invoke();
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (!isActive) return;

        if (other.CompareTag("Player") && isPlayerInZone)
        {
            OnPlayerSpotted?.Invoke();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInZone = false;
        }
    }
}