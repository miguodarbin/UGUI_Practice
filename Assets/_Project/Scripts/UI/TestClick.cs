using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TestClick : MonoBehaviour
{
    public Button button;
    public void OnEnable()
    {
        button.onClick.AddListener(OnClick);
    }

    public void OnClick()
    {
        Debug.Log("OnClick");
    }
}
