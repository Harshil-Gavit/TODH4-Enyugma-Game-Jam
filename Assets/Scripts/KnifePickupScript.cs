using System;
using UnityEngine;

public class KnifePickupScript : MonoBehaviour, IInteractable
{
    [SerializeField] GameObject knifePickupText;
    [SerializeField] private GameObject knife;

    public void Interact()
    {
        knife.SetActive(true);
        Destroy(gameObject);
    }
}
