using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 5;
    public float lifetime = 3f;
    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= lifetime)
        {
            this.transform.position = Vector3.zero;
            timer = 0;
            PoolAPI.Instance.bulletPool.Release(this.gameObject);
        }

        this.transform.Translate(Vector3.forward * (speed * Time.deltaTime));
    }
}