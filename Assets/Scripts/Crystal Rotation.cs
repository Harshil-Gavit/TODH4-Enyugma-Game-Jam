using UnityEngine;

public class CrystalRotation : MonoBehaviour
{
    void Update()
    {
        transform.Rotate(10 * Time.deltaTime, 10 * Time.deltaTime, 10 * Time.deltaTime);
    }
}
