using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChangeNamePanelLogic : MonoBehaviour
{
    public Button overlayImage;
    public TMP_InputField nameInputField;
    public Button submitButton;

    private string tempName;

    private void OnEnable()
    {
        overlayImage.onClick.AddListener(OnOverLayImageClick);
        submitButton.onClick.AddListener(OnSumbitButtonClick);
        nameInputField.onEndEdit.AddListener(OnInputEndEdit);
    }

    private void OnDisable()
    {
        overlayImage.onClick.RemoveListener(OnOverLayImageClick);
        submitButton.onClick.RemoveListener(OnSumbitButtonClick);
        nameInputField.onEndEdit.RemoveListener(OnInputEndEdit);
    }

    private void OnInputEndEdit(string nameData)
    {
        tempName = nameData;
    }


    private void OnSumbitButtonClick()
    {
        GameData.PlayerName = tempName;
        HideThis();
    }

    private void OnOverLayImageClick()
    {
        HideThis();
    }

    private void HideThis()
    {
        tempName = null;
        nameInputField.text = null;
        UIManager.Instance.allPanel["ChangeNamePanel"].SetActive(false);
    }

    private void OnGUI()
    {
        GUIStyle style = new GUIStyle();
        style.fontSize = 40;
        GUI.Label(new Rect(10, 10, 100, 100), "nameInputField.text" + nameInputField.text, style);
        //GUI.Label(new Rect(10, 210, 100, 100), "playerToTargetWorldDirection " + playerToTargetWorldDirection, style);
    }
}