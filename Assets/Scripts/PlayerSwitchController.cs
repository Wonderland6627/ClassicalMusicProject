using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class PlayerSwitchController : MonoBehaviour 
{
    private static PlayerSwitchController _instance;

    public GameObject ancientRole;  //穿越后的角色
    public GameObject modernRole;   //穿越前的角色

    public CinemachineFreeLook freeLook;
    public UnitCamera unitCamera;

    public static PlayerSwitchController Instance
    {
        get
        {
            return _instance;
        }

        set
        {
            _instance = value;
        }
    }

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
        }
    }

    public bool IsAncient()
    {
        return ancientRole.activeInHierarchy;
    }

    public void Switch2Ancient()
    {
        if (IsAncient())
        {
            return;
        }

        ancientRole.transform.position = modernRole.transform.position;

        freeLook.Follow = ancientRole.transform;
        Transform lookAt = ancientRole.transform.Find("LookAt");
        freeLook.LookAt = lookAt;

        unitCamera.target = ancientRole;

        modernRole.SetActive(false);
        ancientRole.SetActive(true);
    }

    public void Switch2Modern()
    {
        if (!IsAncient())
        {
            return;
        }

        modernRole.transform.position = ancientRole.transform.position;

        freeLook.Follow = modernRole.transform;
        Transform lookAt = modernRole.transform.Find("LookAt");
        freeLook.LookAt = lookAt;

        ancientRole = modernRole;

        ancientRole.SetActive(false);
        modernRole.SetActive(true);
    }
}
