using System;
using UnityEngine;

public class CrystalCollect : MonoBehaviour
{
   [SerializeField] private Animator animator;
   [SerializeField] private CrystalRotation crystalRotation;
   [SerializeField] private SphereCollider myCollider;
   [SerializeField] private GameObject beacon;
   private void OnTriggerEnter(Collider other)
   {
      crystalRotation.crystalCollected++;
      animator.enabled = true;
      myCollider.enabled = false;
      Destroy(beacon);
      
   }
}
