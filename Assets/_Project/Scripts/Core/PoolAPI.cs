using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class PoolAPI : MonoBehaviour
{
    public static PoolAPI Instance { get; private set; }


    public GameObject bulletPrefab;
    public ObjectPool<GameObject> bulletPool;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        bulletPool = new ObjectPool<GameObject>(createFunc, actionOnGet, actionOnRelease, actionOnDestroy, true, 5, 10);
    }

    public GameObject createFunc()
    {
        GameObject temp = Instantiate(bulletPrefab);
        temp.SetActive(false);
        return temp;
    }

    public void actionOnGet(GameObject bullet)
    {
        bullet.SetActive(true);
        bullet.transform.position = bulletPosition;
        bullet.transform.rotation = bulletRotation;
    }

    public void actionOnRelease(GameObject bullet)
    {
        bullet.SetActive(false);
    }

    public void actionOnDestroy(GameObject bullet)
    {
        Destroy(bullet);
    }

    private Vector3 bulletPosition;
    private Quaternion bulletRotation;

    public void GetItem(Vector3 position, Quaternion rotation)
    {
        bulletPosition = position;
        bulletRotation = rotation;
        bulletPool.Get();
    }

    private void OnDestroy()
    {
        if (Instance != this)
        {
            return;
        }

        bulletPool.Clear();
        Instance = null;
    }
}