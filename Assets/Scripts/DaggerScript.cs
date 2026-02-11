using UnityEngine;

public class DaggerScript : MonoBehaviour
{
<<<<<<< Updated upstream
   public string[] sceneNames = {"past","future"};
   public static int NextScene = 0;
   [SerializeField] Animator daggerAnimator;
   [SerializeField] private PlayerInput playerInput;
=======
   [SerializeField] private Animator daggerAnimator;
   [SerializeField] private PlayerScript playerScript;
   bool canPlay = true;
   [SerializeField] private Transform cameraRotation;
   [SerializeField] private GameObject portal;
>>>>>>> Stashed changes
   
   public void UsedDagger()
   {
      playerInput.enabled = false;
      daggerAnimator.enabled = true;
      // SceneManager.LoadScene(sceneNames[NextScene]);
      Debug.Log("dagger");
      NextScene++;
   }
}
