using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 5;

    private void Awake()
    {
        Destroy(this.gameObject, 3f);
    }

    private void Update()
    {
        this.transform.Translate(Vector3.forward * (speed * Time.deltaTime));
    }
}