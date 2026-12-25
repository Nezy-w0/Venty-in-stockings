using System.Collections;
using UnityEngine;
using System;

public class Aboba : MonoBehaviour
{
    [Header("яхз")]
    [SerializeField] public Color newColor = Color.red;
    [SerializeField] private Color originalColor = Color.white;

    [Header("яхз2")]
    [SerializeField] private float blinkInterval = 0.4f;

    [Header("я оч сильно хз")]
    [SerializeField] private CamerA cameraScript;   

    private Renderer _renderer;
    private Coroutine _blinkRoutine;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
    }

    private void OnEnable()
    {
        if (cameraScript != null)
            cameraScript.OnAlarmChanged += HandleAlarm;
    }

    private void OnDisable()
    {
        if (cameraScript != null)
            cameraScript.OnAlarmChanged -= HandleAlarm;

        StopBlinking();
    }

    private void HandleAlarm(bool isAlarmed)
    {
        if (isAlarmed)
            StartBlinking();
        else
            StopBlinking();
    }

    private void StartBlinking()
    {
        if (_blinkRoutine != null) return;  
        _blinkRoutine = StartCoroutine(BlinkRoutine());
    }

    private void StopBlinking()
    {
        if (_blinkRoutine != null)
        {
            StopCoroutine(_blinkRoutine);
            _blinkRoutine = null;
        }

        if (_renderer != null)
            _renderer.material.color = originalColor;
    }

    private IEnumerator BlinkRoutine()
    {
        while (true)
        {
            _renderer.material.color = newColor;
            yield return new WaitForSeconds(blinkInterval);
            _renderer.material.color = originalColor;
            yield return new WaitForSeconds(blinkInterval);
        }
    }
}