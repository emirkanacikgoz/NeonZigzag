using UnityEngine;

public class RoadScript : MonoBehaviour
{
    void OnCollisionExit(Collision collision)
    {
        // Ýsim yerine (name), etiketi (Tag) kontrol ediyoruz. Daha garantidir.
        if (collision.gameObject.CompareTag("Player"))
        {
            // 2 saniye sonra yok et
            Destroy(gameObject, 2f);
        }
    }
}