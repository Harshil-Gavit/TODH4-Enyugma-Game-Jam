using UnityEngine;

public class WhetstoneScript : MonoBehaviour
{
    [SerializeField] private GameObject afterWhetstoneDialogue;
    [SerializeField] DaggerScript daggerScript;
    private void OnTriggerEnter(Collider other)
    {
        {
            if (other.CompareTag("Player"))
            {
                Destroy(gameObject);
                daggerScript.canUse = true;
                afterWhetstoneDialogue.SetActive(true);
            }
        }
    }
}
