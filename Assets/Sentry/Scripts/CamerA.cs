using System;
using System.Collections;
using JetBrains.Annotations;
using UnityEngine;

public class CamerA : MonoBehaviour
{
    [SerializeField] private Transform point1;
    [SerializeField] private Transform point2;

    public bool IsAlarmed { get; private set; }

    public event Action<bool> OnAlarmChanged;

    private void Start()
    {
        StartCoroutine(LookCamera());
    }

    private void OnTriggerEnter(Collider other)
    {
        if (IsAlarmed) return;
        IsAlarmed = true;
        OnAlarmChanged?.Invoke(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!IsAlarmed) return;
        IsAlarmed = false;
        OnAlarmChanged?.Invoke(false);
    }

    private IEnumerator LookCamera()
    {
        Quaternion goal1 = Quaternion.LookRotation(point1.position - transform.position);
        Quaternion goal2 = Quaternion.LookRotation(point2.position - transform.position);

        float t = 0f;
        int direction = 1;

        while (true)
        {
            t += direction * Time.deltaTime / 1.5f;

            if (t >= 1f)
            {
                t = 1f;
                direction = -1;
                transform.rotation = goal2;
                yield return new WaitForSeconds(2f);
            }
            else if (t <= 0f)
            {
                t = 0f;
                direction = 1;
                transform.rotation = goal1;
                yield return new WaitForSeconds(2f);
            }

            float smooth = t * t * (3f - 2f * t);
            transform.rotation = Quaternion.Slerp(goal1, goal2, smooth);

            yield return null;
        }
    }
}