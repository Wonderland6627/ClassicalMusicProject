/**
*	Author: #AUTHOR#
*	Version: #VERSION#
*	Date: #DATE#
*	Description: 
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlphaFade : MonoBehaviour 
{
    public CanvasGroup canvasGroup;

    public float fadeCoe = 0.01f;

    public bool isFading = false;

    public void Begin()
    {
        if (!isFading)
        {
            StartCoroutine(StartFade());
        }
    }

    private IEnumerator StartFade()
    {
        isFading = true;
        var sec = new WaitForSeconds(0.02f);
        for (int i = 100; i > 0; i--)
        {
            canvasGroup.alpha += fadeCoe;

            yield return sec;
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
