using System;
using UnityEngine;

public class CrystalCollect : MonoBehaviour
{
   [SerializeField] private Animator animator;
   private void OnTriggerEnter(Collider other)
   {
      animator.enabled = true;
   }
}
