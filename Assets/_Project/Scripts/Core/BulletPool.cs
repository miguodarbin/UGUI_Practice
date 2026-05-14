using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletPool : MonoBehaviour
{
    public GameObject bulletPrefab;
    public int poolSize = 10;
    private Queue<GameObject> bulletPool = new Queue<GameObject>();

    private void Start()
    {
        for (int i = 0; i < poolSize; i++)
        {
            CreateBullet();
        }
    }


    public void CreateBullet()
    {
        GameObject bullet = Instantiate(bulletPrefab);
        bullet.GetComponent<BulletPro>().bulletPool = this;
        bullet.SetActive(false);
        bulletPool.Enqueue(bullet);
    }


    public GameObject GetBullet(Vector3 bornPosition, Quaternion bulletRotation)
    {
        GameObject bullet = null;

        if (bulletPool.Count > 0)
        {
            bullet = bulletPool.Dequeue();
        }
        else
        {
            CreateBullet();
            bullet = bulletPool.Dequeue();
        }

        bullet.SetActive(true);
        bullet.transform.position = bornPosition;
        bullet.transform.rotation = bulletRotation;
        return bullet;
    }

    public void RecycleBullet(GameObject bullet)
    {
        bullet.SetActive(false);
        bulletPool.Enqueue(bullet);
    }
}
//所以说对象池总共就三个核心：创建对象方法，捞对象方法，回收对象方法
//创建的时候告诉对象自己是谁，好让对象调用

