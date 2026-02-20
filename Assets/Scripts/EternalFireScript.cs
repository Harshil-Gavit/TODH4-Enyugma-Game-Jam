using System;
using UnityEngine;

public class EternalFireScript : MonoBehaviour
{
    [SerializeField] private DaggerScript daggerScript;

    void Start()
    {
        daggerScript = GameObject.FindWithTag("dagger")
            .GetComponent<DaggerScript>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            daggerScript.canUse = true;
            Destroy(gameObject);
        }
        
    }
}
