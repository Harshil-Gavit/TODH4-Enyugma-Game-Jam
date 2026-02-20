using UnityEngine;
using UnityEngine.UI;

public class FireDistanceIndicator : MonoBehaviour
{
    public EternalFireManager fireManager;
    public Image indicatorImage;
    public float maxDistance = 100f;

    void Update()
    {
        Transform fire = fireManager.GetCurrentFire();

        if (fire == null) return;

        float distance = Vector3.Distance(transform.position, fire.position);

        float t = Mathf.Clamp01(distance / maxDistance);

        Color color = Color.Lerp(Color.green, Color.red, t);
        indicatorImage.color = color;
    }
}   