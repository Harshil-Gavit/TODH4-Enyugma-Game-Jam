using UnityEngine;

public class WhetstoneScript : MonoBehaviour
{
    [SerializeField] DaggerScript daggerScript;
    private void OnTriggerEnter(Collider other)
    {
        {
            if (other.CompareTag("Player"))
            {
                Destroy(gameObject);
                daggerScript.canUse = true;
            }
        }
    }
}
