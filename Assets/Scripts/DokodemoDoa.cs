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
            doorAnim.SetBool("isOpen", true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            doorAnim.SetBool("isOpen", false);
        }
    }
}
