/**
*	Author: #AUTHOR#
*	Version: #VERSION#
*	Date: #DATE#
*	Description: 
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class NPCShikuang : MonoBehaviour 
{
    public DialogRoot dialogRoot;

    public Animator animator;

    public UnityEvent exEvent;

    private void Start()
    {
        dialogRoot.OnDialogMoveNext += DialogRoot_OnDialogMoveNext;
        dialogRoot.OnDialogFinished += exEvent.Invoke;
    }

    private void DialogRoot_OnDialogMoveNext()
    {
        animator.SetTrigger("Talk");
        Debug.Log("播放说话动作");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (dialogRoot)
            {
                dialogRoot.StartDialog();
            }
            Debug.Log("触发师旷对话");
        }
    }

    private void OnDestroy()
    {
        dialogRoot.OnDialogFinished -= exEvent.Invoke;
        dialogRoot.OnDialogMoveNext -= DialogRoot_OnDialogMoveNext;
    }
}
