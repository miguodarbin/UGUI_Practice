using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pool : MonoBehaviour
{
    public static Pool Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public GameObject bulletPrefab;
    public int bulletCount = 10;

    private Queue<GameObject> pool = new Queue<GameObject>();

    private void OnEnable()
    {
        for (int i = 0; i < bulletCount; i++)
        {
            CreateItem();
        }
    }

    private void CreateItem()
    {
        GameObject temp = Instantiate(bulletPrefab);
        temp.SetActive(false);
        pool.Enqueue(temp);
    }

    public void GetItem(Vector3 bornPos, Quaternion rotation)
    {
        if (pool.Count > 0)
        {
            GameObject temp = pool.Dequeue();
            temp.transform.position = bornPos;
            temp.transform.rotation = rotation;
            temp.SetActive(true);
        }
        else
        {
            CreateItem();
        }
    }

    public void ReleaseItem(GameObject item)
    {
        item.SetActive(false);
        pool.Enqueue(item);
    }
}