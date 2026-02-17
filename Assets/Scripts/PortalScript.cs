using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PortalScript : MonoBehaviour
{
    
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
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    IEnumerator AutoPortal()
    {
        yield return new WaitForSeconds(5f);
        ExpandPortal();
    }
    
}
