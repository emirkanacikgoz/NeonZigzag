using UnityEngine;

public class GameManager : MonoBehaviour
{
    public Transform lastPlatform; // En son koyduðumuz zemin parçasý
    public GameObject platformPrefab; // Kopyalayacaðýmýz zemin kalýbý (Prefab)
    public float offset = 3f; // Zeminimizin boyutu (3x3 olduðu için 3 birim öteye koyacaðýz)

    void Start()
    {
        // Oyun baþlarken hazýrda 20 tane yol parçasý olsun
        for (int i = 0; i < 20; i++)
        {
            CreatePlatform();
        }

        // Bundan sonra her saniye 5 tane yeni yol eklemeye devam et
        InvokeRepeating("CreatePlatform", 1f, 0.2f);
    }

    void CreatePlatform()
    {
        Vector3 spawnPosition = Vector3.zero;

        // Rastgele sayý tut: 0 gelirse Düz (Z), 1 gelirse Sað (X) tarafa yol yap
        float random = Random.Range(0, 2);

        if (random < 1)
        {
            // Ýleri yönde (Z) yeni pozisyon belirle
            spawnPosition = lastPlatform.position + Vector3.forward * offset;
        }
        else
        {
            // Sað yönde (X) yeni pozisyon belirle
            spawnPosition = lastPlatform.position + Vector3.right * offset;
        }

        // Yeni parçayý oluþtur (Instantiate = Yaratmak demektir)
        lastPlatform = Instantiate(platformPrefab, spawnPosition, Quaternion.identity).transform;
    }
}