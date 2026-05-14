using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TestToggle : MonoBehaviour
{
    public Toggle toggle;
    private ToggleGroup toggleGroup;

    private void Start()
    {
        toggle.onValueChanged.AddListener((ison) => { Debug.Log(ison); });
        
    }
}