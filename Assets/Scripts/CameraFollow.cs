using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // Takip edilecek hedef (Bizim Top)
    private Vector3 offset;  // Kamera ile top arasýndaki mesafe farký

    void Start()
    {
        // Oyun baþlarken kamera ile top arasýndaki mesafeyi ölçüp hafýzaya atýyoruz
        offset = transform.position - target.position;
    }

    void LateUpdate()
    {
        // Her karede kameranýn pozisyonunu güncelliyoruz
        if (target != null) // Eðer top hala hayattaysa
        {
            transform.position = target.position + offset;
        }
    }
}