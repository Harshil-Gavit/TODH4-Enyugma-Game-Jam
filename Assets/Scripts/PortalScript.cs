using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PortalScript : MonoBehaviour
{
    
    public string[] sceneNames = {"past","future"};
    private static int _nextScene = 0;
    
    [SerializeField] private Animator portalAnimator;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ExpandPortal();
            StartCoroutine(ChangeScene());
        }
    }
    
    private void ExpandPortal()
    {
        Debug.Log("Expanding Portal");
        portalAnimator.Play("PortalExpand");
    }

    IEnumerator ChangeScene()
    {
        yield return new WaitForSeconds(5f);
        SceneManager.LoadScene(sceneNames[_nextScene]);
    }
    
}
