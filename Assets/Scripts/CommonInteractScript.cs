using UnityEngine;

public class CommonInteractScript : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject[] createNew;
    public void Interact()
    {
        foreach (GameObject i in createNew)
            i.SetActive(true);
        Destroy(gameObject);
    }
}
