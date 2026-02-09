using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class DaggerScript : MonoBehaviour
{
   public string[] sceneNames = {"past","future"};
   public static int NextScene = 0;
   [SerializeField] private Animator daggerAnimator;
   [SerializeField] private PlayerScript playerScript;
   bool canPlay = true;
   [SerializeField] private int snapSpeed = 10;
   [SerializeField] private Transform cameraRotation;
   [SerializeField] private GameObject portal;
   
   private bool canUse = true;
   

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
      }
      
      // SceneManager.LoadScene(sceneNames[NextScene]);
      // NextScene++;
   }
   

   void DaggerUsedEnd()
   {
      playerScript.EnableInput();
      canPlay = true;
   }
}
