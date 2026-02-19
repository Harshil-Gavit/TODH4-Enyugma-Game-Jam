using UnityEngine;
using System.Collections;

public class CommonInteractScript : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject[] enableObj;
    [SerializeField] private GameObject[] destroyObj;
    [SerializeField] private float[] enableSeconds;
    [SerializeField] private float[] destroySeconds;
    public void Interact()
    {
        for(int i = 0; i < enableObj.Length; i++)
        {
            StartCoroutine(EnableObj(enableObj[i], enableSeconds[i]));

        }
        for(int i = 0; i < enableObj.Length; i++)
        {
            StartCoroutine(DestroyObj(destroyObj[i], destroySeconds[i]));

        }
    }
    

    IEnumerator EnableObj(GameObject i, float time)
    {
        yield return new WaitForSeconds(time);
        i.SetActive(true);
    }

    IEnumerator DestroyObj(GameObject i, float time)
    {
        yield return new WaitForSeconds(time);
        Destroy(i);
    }

}
