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

    Quaternion rotation;
    public float rotateSpeed = 10f;
    public float moveSpeed = 5f;

    private void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            TakeDamage(10);
        }
        

        
        if (isMoving)
        {
            transform.Translate(Vector3.forward * (moveSpeed * Time.deltaTime));
            Debug.DrawRay(this.transform.position, mouseDirection * 100, Color.red);
            rotation = Quaternion.LookRotation(mouseDirection);
            this.transform.rotation = Quaternion.Slerp(this.transform.rotation, rotation, rotateSpeed * Time.deltaTime);
        }
    }


    public float speed = 5;
    bool isMoving = false;
    private Vector3 mouseDirection = Vector3.zero;

    private void OnDragControllerCore(Vector2 inMouseDireaction)
    {
        mouseDirection.x = inMouseDireaction.x;
        mouseDirection.z = inMouseDireaction.y;
        isMoving = true;
    }

    private void OnEndDragControllerCore()
    {
        isMoving = false;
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
            GamePanelLogic.Instance.onDragControllerCore += OnDragControllerCore;
            GamePanelLogic.Instance.onEndDragControllerCore += OnEndDragControllerCore;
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
        GamePanelLogic.Instance.onDragControllerCore += OnDragControllerCore;
        GamePanelLogic.Instance.onEndDragControllerCore += OnEndDragControllerCore;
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
            GamePanelLogic.Instance.onDragControllerCore -= OnDragControllerCore;
            GamePanelLogic.Instance.onEndDragControllerCore -= OnEndDragControllerCore;
        }
    }
}