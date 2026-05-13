using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GamePanelLogic : MonoBehaviour
{
    public Button fireButton;

    private void OnEnable()
    {
        fireButton.onClick.AddListener(OnFireButtonClicked);
    }

    private void OnFireButtonClicked()
    {
        Debug.Log("OnFireButtonClicked");
    }

    private void OnDisable()
    {
        fireButton.onClick.RemoveAllListeners();
    }
}
