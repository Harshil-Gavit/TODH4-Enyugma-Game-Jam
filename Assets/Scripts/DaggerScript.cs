using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class DaggerScript : MonoBehaviour
{
   public string[] sceneNames = {"past","future"};
   public static int NextScene = 0;
   [SerializeField] Animator daggerAnimator;
   [SerializeField] private PlayerInput playerInput;
   
   public void UsedDagger()
   {
      playerInput.enabled = false;
      daggerAnimator.enabled = true;
      // SceneManager.LoadScene(sceneNames[NextScene]);
      Debug.Log("dagger");
      NextScene++;
   }
}
