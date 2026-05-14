using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletPro : MonoBehaviour
{
    public float speed = 10;
    public BulletPool bulletPool;
    public float lifeTime = 2f;
    public float duration;
    public float timer = 0;
    

    private void Update()
    {
        this.transform.position += transform.forward * (speed * Time.deltaTime);
        timer += Time.deltaTime;
        if (timer >= lifeTime)
        {
            bulletPool.RecycleBullet(this.gameObject);
            duration = 0;
            timer = 0;
        }

    }
    
}