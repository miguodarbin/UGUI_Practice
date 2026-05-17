using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth_DirectCall : MonoBehaviour
{
    [SerializeField] private HpBar_DirectCall hpBar;
    private int currentHp = 100;

    private void Start()
    {
        hpBar.SetHpBarHp(100);
        Debug.Log("玩家初始血量：" + currentHp);
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            TakeDamage(10);
        }
    }

    private void TakeDamage(int damage)
    {
        currentHp -= damage;
        currentHp = Mathf.Clamp(currentHp, 0, 100);
        hpBar.SetHpBarHp(currentHp);
        Debug.Log("玩家受到伤害，当前真实血量：" + currentHp);
    }
}