using UnityEngine;
using UnityEngine.SceneManagement; // <-- BU SATIR ÇOK ÖNEMLÝ (Sahne yönetimi için)

public class PlayerController : MonoBehaviour
{
    [Header("Hýz Ayarlarý")]
    public float moveSpeed = 5f;

    private bool movingRight = true;
    private bool isGameStarted = false;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            isGameStarted = true;
        }

        if (!isGameStarted) return;

        if (Input.GetMouseButtonDown(0))
        {
            ChangeDirection();
        }

        // --- DÜÞME KONTROLÜ ---
        // Eðer topun Yüksekliði (Y) -2'nin altýna indiyse:
        if (transform.position.y < -2f)
        {
            RestartGame();
        }
    }

    void FixedUpdate()
    {
        if (!isGameStarted) return;

        Vector3 movement;

        if (movingRight)
        {
            movement = Vector3.forward;
        }
        else
        {
            movement = Vector3.right;
        }

        // --- DÜZELTME BURADA ---
        // Eski kod yerçekimini iptal ediyordu.
        // Þimdi diyoruz ki: X ve Z hýzýný biz belirleyelim, ama Y (düþme) hýzýna KARIÞMAYALIM.

        rb.linearVelocity = new Vector3(movement.x * moveSpeed, rb.linearVelocity.y, movement.z * moveSpeed);
    }

    void ChangeDirection()
    {
        movingRight = !movingRight;
    }

    void RestartGame()
    {
        // Þu an açýk olan sahneyi (Leveli) baþtan yükle
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}