using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class Tank : MonoBehaviour
{
    public Transform emissionPoint;
    public PoolAPI poolAPI;
    public AudioClip fireSound;

    private int hp = 100;
    public event UnityAction<int> onHpChange;

    public int Hp
    {
        get { return hp; }
        set
        {
            hp = Mathf.Clamp(value, 0, 120);
            onHpChange.Invoke(hp);
        }
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            TakeDamage(10);
        }
    }

    public void TakeDamage(int damage)
    {
        Hp -= damage;
    }

    public void addHp(int hp)
    {
        Hp += hp;
    }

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