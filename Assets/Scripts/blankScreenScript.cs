using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class BlankScreenScript : MonoBehaviour
{
    [SerializeField] PlayerInput playerInput;

    private void OnEnable()
    {
        playerInput.enabled = false;
    }

    private void OnDisable()
    {
        playerInput.enabled = true;
    }
}
