using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSwitch : MonoBehaviour 
{
    public enum SwitchType
    {
        ToAncient,
        ToModern,
    }

    public SwitchType type;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            switch (type)
            {
                case SwitchType.ToAncient:
                    PlayerSwitchController.Instance.Switch2Ancient();
                    break;
                case SwitchType.ToModern:
                    PlayerSwitchController.Instance.Switch2Modern();
                    break;
            }
        }
    }
}
