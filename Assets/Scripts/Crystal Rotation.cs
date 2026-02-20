using System;
using UnityEngine;

public class CrystalRotation : MonoBehaviour
{
    [SerializeField] public int crystalCollected = 0;
    [SerializeField] private DaggerScript daggerScript;
    [SerializeField] private BoxCollider crystalCollider;
    void Update()
    {
        if (crystalCollected == 6)
        {
            transform.Rotate(10 * Time.deltaTime, 10 * Time.deltaTime, 10 * Time.deltaTime);
            crystalCollider.enabled = true;
            
        }
            
    }

    private void OnTriggerEnter(Collider other)
    {
        daggerScript.canUse =  true;
        Destroy(gameObject);
    }
}
