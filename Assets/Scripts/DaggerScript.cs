using System.Collections;
using UnityEngine;

public class DaggerScript : MonoBehaviour
{
   [SerializeField] private Animator daggerAnimator;
   [SerializeField] private PlayerScript playerScript;
   [SerializeField] private Transform cameraRotation;
   [SerializeField] private GameObject portal;
   [SerializeField] private GameObject cannotUseNow;
   [SerializeField] private AudioSource cannotUseDaggerSFX;
   
   public bool canUse = true;
   bool canPlay = true;
   

   public void DaggerUsedStart()
   {
      if(canPlay)
      {
         daggerAnimator.Play("dagger using", 0, 0f);
         playerScript.DisableInput();
         canPlay = false;
         if (canUse)
         {
            Instantiate(portal, transform.position + transform.forward * 2f, transform.rotation);
            canUse = false;
         }
         else
         {
            StopAllCoroutines();
            cannotUseDaggerSFX.Play();
            StartCoroutine(cannotUseText());
         }
      }
      
      // SceneManager.LoadScene(sceneNames[NextScene]);
      // NextScene++;
   }
   

   void DaggerUsedEnd()
   {
      playerScript.EnableInput();
      canPlay = true;
   }

   IEnumerator cannotUseText()
   {
      cannotUseNow.SetActive(true);
       yield return new WaitForSeconds(2f);
       cannotUseNow.SetActive(false);
   }
}
