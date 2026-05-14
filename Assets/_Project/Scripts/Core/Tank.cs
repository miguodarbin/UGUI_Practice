using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Tank : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform emissionPoint;
    public Pool pool;

    private void OnEnable()
    {
        if (GamePanelLogic.Instance != null)
        {
            GamePanelLogic.Instance.onFireButtonClicked += Fire;
        }
        else
        {
            Debug.Log("GamePanelLogic.Instance == null");
        }

    }

    public void Fire()
    {
        pool.GetItem(emissionPoint.position, emissionPoint.rotation);
    }

    private void OnDisable()
    {
        if (GamePanelLogic.Instance != null)
        {
            GamePanelLogic.Instance.onFireButtonClicked -= Fire;
        }
    }
}