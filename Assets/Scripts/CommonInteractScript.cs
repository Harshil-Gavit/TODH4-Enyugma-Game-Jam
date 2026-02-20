using UnityEngine;
using System.Collections;
using TMPro;

public class CommonInteractScript : MonoBehaviour, IInteractable
{
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private string nextHint;
    [SerializeField] private GameObject[] enableObj;
    [SerializeField] private float[] enableSeconds;
    
    [SerializeField] private GameObject[] disableObj;
    [SerializeField] private float[] disableSeconds;
    
    [SerializeField] private GameObject[] destroyObj;
    [SerializeField] private float[] destroySeconds;
    public void Interact()
    {
        text.text = nextHint;
        int enableCount = Mathf.Min(enableObj.Length, enableSeconds.Length);
        int disableCount = Mathf.Min(enableObj.Length, disableSeconds.Length);
        int destroyCount = Mathf.Min(destroyObj.Length, destroySeconds.Length);
    
        for (int i = 0; i < enableCount; i++)
        {
            StartCoroutine(EnableObj(enableObj[i], enableSeconds[i]));
        }
        
        for (int i = 0; i < disableCount; i++)
        {
            StartCoroutine(DisableObj(disableObj[i], disableSeconds[i]));
        }

        for (int i = 0; i < destroyCount; i++)
        {
            StartCoroutine(DestroyObj(destroyObj[i], destroySeconds[i]));
        }
    }
    

    IEnumerator EnableObj(GameObject obj, float time)
    {
        yield return new WaitForSeconds(time);
        obj.SetActive(true);
    }
    
    IEnumerator DisableObj(GameObject obj, float time)
    {
        yield return new WaitForSeconds(time);
        obj.SetActive(false);
    }

    IEnumerator DestroyObj(GameObject obj, float time)
    {
        yield return new WaitForSeconds(time);
        Destroy(obj);
    }

}
