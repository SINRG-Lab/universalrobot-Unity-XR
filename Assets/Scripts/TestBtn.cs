using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TestBtn : MonoBehaviour
{
    [SerializeField] private TMP_Text buttonText;  
    public void onConnect()
    {
        buttonText.text = "Connected!!!";
    }

    public void onDisconnect()
    {
        buttonText.text = "Disconnected!!!";
    }
}