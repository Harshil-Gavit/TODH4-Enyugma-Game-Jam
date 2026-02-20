using UnityEngine;
using System.Collections;

public class EternalFireManager : MonoBehaviour
{
    public GameObject firePrefab;
    public Transform[] spawnPoints;
    public float fireDuration = 300f; // 5 minutes

    private GameObject currentFire;

    void Start()
    {
        SpawnFire();
    }

    void SpawnFire()
    {
        if (currentFire != null)
            Destroy(currentFire);

        int randomIndex = Random.Range(0, spawnPoints.Length);
        currentFire = Instantiate(firePrefab, 
            spawnPoints[randomIndex].position, 
            Quaternion.identity);

        StartCoroutine(FireTimer());
    }

    IEnumerator FireTimer()
    {
        yield return new WaitForSeconds(fireDuration);
        SpawnFire();
    }

    public Transform GetCurrentFire()
    {
        if (currentFire != null)
            return currentFire.transform;
        return null;
    }
}