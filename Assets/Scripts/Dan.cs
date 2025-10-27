using UnityEngine;

public class Dan : MonoBehaviour
{
    [Header("Cấu hình đạn")]
    public float speed = 20f;       // tốc độ bay của đạn
    public bool x2dame = false;    // nếu true thì đạn gây 3x damage

    private Rigidbody2D rb;
    private PlayerController player;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = FindObjectOfType<PlayerController>();

        if (rb == null)
        {
            Debug.LogWarning("Không tìm thấy Rigidbody2D trên đạn!");
        }

        if (player == null)
        {
            Debug.LogWarning("Không tìm thấy PlayerController trong scene!");
        }
    }

    void Update()
    {
        // Di chuyển đạn hướng lên
        transform.Translate(Vector2.up * speed * Time.deltaTime);

        // Hủy đạn khi bay ra khỏi màn hình
        if (transform.position.y > 6f)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            var enemy = other.GetComponent<thienthachdichuyen>();
            if (enemy != null && player != null)
            {
                float dame = player.damehientai;

                // Nếu đạn x3 damage thì nhân 3
                if (x2dame)
                {
                    dame *= 2;
                }

                // Gây sát thương cho enemy
                enemy.TakeDame(dame);
            }
            else
            {
                Debug.LogWarning("Không tìm thấy thienthachdichuyen hoặc player!");
            }

            // Hủy viên đạn sau khi chạm enemy
            Destroy(gameObject);
        }
    }
}
