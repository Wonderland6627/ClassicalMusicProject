/**
*	Author: #AUTHOR#
*	Version: #VERSION#
*	Date: #DATE#
*	Description: 
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialogPanel : MonoBehaviour 
{
    [Header("对话内容")]
    public string dialogStr;

    public Text dialogTxt;

    private void Start()
    {
        dialogTxt.text = dialogStr;
    }
}
