using UnityEngine;

public class BirdController : MonoBehaviour
{
    [Header("Movement")]
    public float flapForce = 5f;
    public float maxRotation = 45f;
    public float rotationSpeed = 5f;

    [Header("Effects")]
    public GameObject explosionPrefab;
    public AudioClip explosionSound;
    public GameObject tapToPlayText;

    private Rigidbody2D rb;
    private bool isAlive = true;
    private bool hasStarted = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.simulated = false; // Vô hiệu hóa vật lý ban đầu
        transform.rotation = Quaternion.identity;

        if (tapToPlayText != null)
            tapToPlayText.SetActive(true);
    }

    void Update()
    {
        // Nhấn lần đầu để bắt đầu game
        if (!hasStarted && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space)))
        {
            hasStarted = true;
            rb.simulated = true;
            rb.linearVelocity = Vector2.up * flapForce;

            if (tapToPlayText != null)
                tapToPlayText.SetActive(false);

            GameManager.instance.SetGameStarted(); // ✅ bật PipeSpawner
            return;
        }

        if (!hasStarted || !isAlive) return;

        // Nhấn để bay lên
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            rb.linearVelocity = Vector2.up * flapForce;
        }

        RotateBird();
    }

    void RotateBird()
    {
        float angle = rb.linearVelocity.y > 0
            ? maxRotation
            : Mathf.Lerp(maxRotation, -maxRotation, -rb.linearVelocity.y / 10f);

        Quaternion targetRotation = Quaternion.Euler(0, 0, angle);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isAlive) return;

        isAlive = false;
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;

        Vector3 impactPos = transform.position;

        // Rung camera
        if (CameraShake.instance != null)
            CameraShake.instance.Shake(0.5f, 0.5f);

        // Âm thanh nổ
        if (explosionSound != null)
            AudioSource.PlayClipAtPoint(explosionSound, impactPos);

        // Hiệu ứng nổ
        if (explosionPrefab != null)
            Instantiate(explosionPrefab, impactPos, Quaternion.identity);

        // StartCoroutine(DelayGameOver(0.5f));
        // ✅ Sau khi đợi, tắt chim
        gameObject.SetActive(false);

        // Gọi game over
        GameManager.instance.GameOver();
    }

}