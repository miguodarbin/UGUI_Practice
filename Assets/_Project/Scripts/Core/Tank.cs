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
            StartCoroutine(SubscribeDelay());
        }
    }

    private int timer = 0;

    IEnumerator SubscribeDelay()
    {
        while (GamePanelLogic.Instance == null)
        {
            timer++;
            if (timer >= 1000)
            {
                Debug.LogError("超时");
                break;
            }

            yield return null;
        }
        
        GamePanelLogic.Instance.onFireButtonClicked += Fire;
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