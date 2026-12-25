using UnityEngine;
using System.Collections;

public class AlarmLighty : MonoBehaviour
{
    [Header("Lamp")]
    public Light lamp;
    public Color calmColor = Color.white;
    public Color alarmColor = Color.red;

    [Header("Alarm")]
    public float alarmDuration = 4f;
    public float blinkInterval = 0.25f;

    private Coroutine alarmCoroutine;
    private CameraSS camera;

    void Start()
    {
        camera = FindObjectOfType<CameraSS>();
        if (camera != null)
        {
            camera.OnPlayerSpotted += StartAlarm;
        }

        if (lamp != null)
            lamp.color = calmColor;
    }

    void OnDestroy()
    {
        if (camera != null)
            camera.OnPlayerSpotted -= StartAlarm;
    }

    public void StartAlarm()
    {
        if (alarmCoroutine != null)
            StopCoroutine(alarmCoroutine);

        alarmCoroutine = StartCoroutine(AlarmRoutine());
    }

    IEnumerator AlarmRoutine()
    {
        float timer = 0f;

        while (timer < alarmDuration)
        {
            lamp.color = alarmColor;
            yield return new WaitForSeconds(blinkInterval / 2f);

            lamp.color = Color.black;
            yield return new WaitForSeconds(blinkInterval / 2f);

            timer += blinkInterval;
        }

        lamp.color = calmColor;
        alarmCoroutine = null;
    }
}