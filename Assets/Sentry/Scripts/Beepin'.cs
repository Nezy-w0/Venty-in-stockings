using UnityEngine;
using System.Collections;
using System;

public class Lightty : MonoBehaviour

{
    [Header("burp")]
    public AudioSource audioSource;
    
    public float interval = 1f;

    void Start()
    {
        StartCoroutine(Beep());
    }

    IEnumerator Beep()
    {
        while (true)
        {

            if (audioSource != null)

            yield return new WaitForSeconds(interval / 2f);

            yield return new WaitForSeconds(interval / 2f);
        }
    }
}
