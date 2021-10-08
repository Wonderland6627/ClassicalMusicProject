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
using UnityEngine.Video;

public class NPCQiaofu : MonoBehaviour 
{
    public DialogRoot dialogRoot;

    public VideoPlayer videoPlayer;

    public UnityEvent exEvent;

    private void Start()
    {
        dialogRoot.OnDialogFinished += DialogRoot_OnDialogFinished;
    }

    private void DialogRoot_OnDialogFinished()
    {
        if (videoPlayer && !videoPlayer.isPlaying)
        {
            if (exEvent != null)
            {
                exEvent.Invoke();
            }

            videoPlayer.Play();
            Debug.Log("播放演出");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("触发樵夫对话");
            if (dialogRoot)
            {
                dialogRoot.StartDialog();
            }
        }
    }

    private void OnDestroy()
    {
        dialogRoot.OnDialogFinished -= DialogRoot_OnDialogFinished;
    }
}
