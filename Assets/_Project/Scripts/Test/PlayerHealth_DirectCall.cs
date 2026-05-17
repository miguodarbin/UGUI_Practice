using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class PlayerHealth_DirectCall : MonoBehaviour,IHealth
{
     private int currentHp = 100;
    
    
    
     private void Start()
     {
         onHpChange.Invoke(currentHp);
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
         onHpChange.Invoke(currentHp);
         Debug.Log("玩家受到伤害，当前真实血量：" + currentHp);
     }
    
    public event UnityAction<int> onHpChange;
    
}