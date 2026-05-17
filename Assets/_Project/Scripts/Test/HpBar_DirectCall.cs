using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HpBar_DirectCall : MonoBehaviour
{
    public GameObject player;

    private Slider hpBar;

    private void Awake()
    {
        haveHealthObj = player.GetComponent<IHealth>();
        hpBar = this.GetComponent<Slider>();
        hpBar.maxValue = 100;
        hpBar.minValue = 0;
        hpBar.value = 100;
    }

    private void OnEnable()
    {
        haveHealthObj.onHpChange += SetHpBarHp;
    }

    private void OnDisable()
    {
        haveHealthObj.onHpChange -= SetHpBarHp;
    }

    //这个脚本要set一个血量，但是他自身没有数据，所以需要一个提供数据的一个对象
    //可是能提供数据的对象有很多，我不可能都在这个脚本里列出来，或者弄好几个处理数据的HpBar
    //所以我这个HpBar就规定了，我要处理的不是某个对象，而是我要处理有 能给我数据的能力的对象
    //所以我需要定义一个“能力协议”，对能力协议进行处理


    public IHealth haveHealthObj;

    public void SetHpBarHp(int value)
    {
        hpBar.value = value;
        Debug.Log("血条 UI 已更新，当前显示血量:" + value);
    }
}