/**
*	Author: #AUTHOR#
*	Version: #VERSION#
*	Date: #DATE#
*	Description: 
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boot : MonoBehaviour 
{
    public AlphaFade fade;

    private void Update()
    {
        return;

        if (Input.GetMouseButtonDown(0))
        {
            fade.Begin();
            Destroy(gameObject);
        }
    }
}
