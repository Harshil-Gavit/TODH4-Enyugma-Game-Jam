using UnityEngine;

public class CommonInteractScript : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject[] createNew;
    [SerializeField] private GameObject[] destroyObj;
    public void Interact()
    {
        foreach (GameObject i in createNew)
            i.SetActive(true);
        foreach (GameObject i in destroyObj)
            Destroy(i);
    }
}
