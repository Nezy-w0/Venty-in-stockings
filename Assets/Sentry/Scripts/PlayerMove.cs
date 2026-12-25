using UnityEngine;
using System;

public class PlayerMove : MonoBehaviour
{
    [SerializeField]
    private float _speed = 3f;
    [SerializeField]
    private float _cameraspeed = 30f;
    void Update()
    {
        float vertical = Input.GetAxis("Vertical");
        float horizontal = Input.GetAxis("Horizontal");
        Vector3 direction = new Vector3(vertical, 0, 0);
        transform.Translate (direction * _speed * Time.deltaTime);
        Vector3 rotate = new Vector3(0, horizontal, 0);
        transform.Rotate(rotate * _cameraspeed * Time.deltaTime);
    }
}
