using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HpBar_DirectCall : MonoBehaviour
{
    public PlayerHealth_DirectCall playerHealth;
    
    private Slider hpBar;
    private void Awake()
    {
        hpBar = this.GetComponent<Slider>();
        hpBar.maxValue = 100;
        hpBar.minValue = 0;
        hpBar.value = 100;
    }

    private void OnEnable()
    {
        playerHealth.onHpChange += SetHpBarHp;
    }

    private void OnDisable()
    {
        playerHealth.onHpChange -= SetHpBarHp;
    }

    public void SetHpBarHp(int value)
    {
        hpBar.value = value;
        Debug.Log("血条 UI 已更新，当前显示血量:" + value);
    }
}
