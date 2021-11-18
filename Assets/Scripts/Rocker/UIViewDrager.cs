/**
*	Author: #AUTHOR#
*	Version: #VERSION#
*	Date: #DATE#
*	Description: 
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIViewDrager : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public UnitCamera unitCamera;

    public void OnPointerDown(PointerEventData eventData)
    {
        unitCamera.isDrag = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        unitCamera.isDrag = false;
    }
}
