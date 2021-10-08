/**
*	Author: #AUTHOR#
*	Version: #VERSION#
*	Date: #DATE#
*	Description: 
*/

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialogRoot : MonoBehaviour 
{
    public List<DialogPanel> dialogPanelsList;

    public int currentIndex = 0;

    public event Action OnDialogMoveNext;
    public event Action OnDialogFinished;

    private void Update()
    {
        if (!this.enabled)
        {
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            MoveNext();
        }
    }

    public void StartDialog()
    {
        gameObject.SetActive(true);

        MoveNext();
    }

    public void MoveNext()
    {
        dialogPanelsList.ForEach((item) =>
        {
            item.gameObject.SetActive(false);
        });

        if (currentIndex >= dialogPanelsList.Count)
        {
            currentIndex = 0;

            if (OnDialogFinished != null)
            {
                OnDialogFinished.Invoke();
            }

            gameObject.SetActive(false);

            return;
        }

        dialogPanelsList[currentIndex].gameObject.SetActive(true);
        currentIndex++;

        if (OnDialogMoveNext != null)
        {
            OnDialogMoveNext.Invoke();
        }
    }
}
