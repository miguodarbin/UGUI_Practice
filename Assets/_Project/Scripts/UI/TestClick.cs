using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TestClick : MonoBehaviour
{
    
    private void Start()
    {
        this.gameObject.GetComponent<TextMeshProUGUI>().text = "生命值Click";
    }
}
