Using UnityEngine;
Using System;

public class Basics : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(ExampleCoroutine());
    }

    private IEnumerator ExampleCoroutine()
    {
        transform.Rotate(0, -70, 0);
        yield return new WaitForSeconds(1);
        transform.Rotate(0, 70, 0);
    }
}
