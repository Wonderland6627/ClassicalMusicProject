using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DokodemoDoa : MonoBehaviour 
{
    public Animator doorAnim;

    private void Start()
    {
        doorAnim = GetComponent<Animator>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CancelInvoke();
            doorAnim.SetTrigger("Open");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Invoke("CloseDoor", 2f);
        }
    }

    private void CloseDoor()
    {
        doorAnim.SetTrigger("Close");
    }
}
