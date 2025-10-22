using UnityEngine;

public class thienthachdichuyen : MonoBehaviour
{
    [Header("Thiết lập cơ bản")]
    public Vector2 huongRoi = Vector2.down;
    public GameObject thienthach;
    public float speed = 1f;

    [Header("Máu thiên thạch")]
    public ThanhMauThienThach thanhMau;
    public float thanhmauhientai;
    public float thanhmauToiDa = 100f;

    [Header("Sát thương gây cho Player")]
    public float dame = 10f;

    // ⚡ Biến static giúp tăng độ khó dần
    public static float heSoTangToc = 0f;  // Mỗi lần thiên thạch bự nổ → tăng biến này
    private float tocDoBanDau;             // Ghi nhớ tốc độ ban đầu để tính toán

    void Start()
    {
        // Lưu tốc độ ban đầu
        tocDoBanDau = speed;

        // Cộng thêm độ khó hiện tại
        speed += heSoTangToc;

        // Khởi tạo máu
        thanhmauhientai = thanhmauToiDa;

        // Cập nhật thanh máu
        if (thanhMau != null)
        {
            thanhMau.capnhatthanhmau(thanhmauhientai, thanhmauToiDa);
        }

        // Nếu chưa gán chính mình → tự gán
        if (thienthach == null)
        {
            thienthach = gameObject;
        }
    }

    void Update()
    {
        thienthach.transform.Translate(Vector2.down * speed * Time.deltaTime);

        if (thienthach.transform.position.y < -6f)
        {
            Destroy(thienthach);
        }

        if (thanhmauhientai <= 0)
        {
            Die();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController player = collision.gameObject.GetComponent<PlayerController>();
            if (player != null)
            {
                player.TakeDame(dame);
            }

            Die();
        }
    }

    public void TakeDame(float satThuong)
    {
        thanhmauhientai -= satThuong;
        if (thanhmauhientai < 0) thanhmauhientai = 0;

        if (thanhMau != null)
        {
            thanhMau.capnhatthanhmau(thanhmauhientai, thanhmauToiDa);
        }

        if (thanhmauhientai <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("💥 Thiên thạch bị phá hủy!");
        Destroy(thienthach);

        // ⚡ Nếu thiên thạch này là "thiên thạch bự" thì tăng độ khó
        if (gameObject.CompareTag("BigMeteor"))  // Tag này bạn đặt cho thiên thạch bự
        {
            heSoTangToc += 0.2f; // Mỗi lần tăng 0.2 speed
            Debug.Log($"🚀 Độ khó tăng! Tốc độ thiên thạch mới: +{heSoTangToc}");
            spawnthienthach.heSoTangSoLuong += 1; // ✅ Tăng số lượng thiên thạch spawn lần sau
        }

    }
}
