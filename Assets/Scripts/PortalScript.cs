using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PortalScript : MonoBehaviour
{
    
    public string[] sceneNames = {"past","future"};
    private static int _nextScene = 0;
    
    [SerializeField] private Animator portalAnimator;
    [SerializeField] private AudioSource portalCreated;
    [SerializeField] private AudioSource portalOpened;
    
    private void Awake()
    {
        StartCoroutine(AutoPortal());
    }

    

    
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            portalCreated.Stop();
            portalOpened.Play();
            ExpandPortal();
            StartCoroutine(ChangeScene());
        }
    }
    
    private void ExpandPortal()
    {
        portalAnimator.Play("PortalExpand");
    }

    IEnumerator ChangeScene()
    {
        yield return new WaitForSeconds(5f);
        SceneManager.LoadScene(sceneNames[_nextScene]);
    }
    IEnumerator AutoPortal()
    {
        yield return new WaitForSeconds(5f);
        ExpandPortal();
    }
    
}
