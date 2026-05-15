using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Tank : MonoBehaviour
{
    public Transform emissionPoint;
    public PoolAPI poolAPI;
    public AudioClip fireSound;
    
    private void OnEnable()
    {
        if (GamePanelLogic.Instance != null)
        {
            GamePanelLogic.Instance.onFireButtonClicked += Fire;
        }
        else
        {
            Debug.LogError("GamePanelLogic.Instance == null");
        }
    }

    public void Fire()
    {
        poolAPI.GetItem(emissionPoint.position, emissionPoint.rotation);
        AudioManager.Instance.PlaySound(fireSound);
    }

    private void OnDisable()
    {
        if (GamePanelLogic.Instance != null)
        {
            GamePanelLogic.Instance.onFireButtonClicked -= Fire;
        }
    }
}