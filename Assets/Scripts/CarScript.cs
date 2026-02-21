using UnityEngine;

public class CarScript : MonoBehaviour
{
    [SerializeField] GameObject explosionPrefab;
    [SerializeField] GameObject firePrefab;
    [SerializeField] private GameObject explodeLocation;
    [SerializeField] private GameObject acceptanceDialogue;

    public void CarExplode()
    {
        Instantiate(explosionPrefab, explodeLocation.transform.position, Quaternion.identity);

        GameObject fire = Instantiate(firePrefab, explodeLocation.transform.position, Quaternion.identity);
        fire.transform.SetParent(explodeLocation.transform);
    }

    public void Acceptance()
    {
        acceptanceDialogue.SetActive(true);
    }
}
