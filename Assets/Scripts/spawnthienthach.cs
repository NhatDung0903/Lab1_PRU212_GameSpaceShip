using UnityEngine;

public class spawnthienthach : MonoBehaviour
{
    [Header("Cấu hình spawn")]
    public GameObject[] gameObjects;   // Danh sách prefab thiên thạch nhỏ
    public float spawnInterval = 2f;   // Thời gian giữa các lần spawn
    private float timer;               // Bộ đếm thời gian
    public GameObject thienthachsieubu; // Prefab thiên thạch siêu bự

    [Header("Điều khiển logic")]
    private bool timestop = false;
    private float i; // đếm thời gian để spawn thiên thạch siêu bự

    // ⚡ Biến static giúp tăng số lượng thiên thạch mỗi khi Boss (thiên thạch bự) bị tiêu diệt
    public static int heSoTangSoLuong = 0;

    void Awake()
    {
        timer = spawnInterval; // Spawn ngay khi bắt đầu
    }

    void Update()
    {
        // Nếu đang tạm dừng (boss chưa bị phá hủy) thì không spawn
        if (timestop) return;

        timer += Time.deltaTime;
        i += Time.deltaTime;

        // Khi đến thời điểm spawn
        if (timer >= spawnInterval)
        {
            timer = 0f;

            // Số lượng thiên thạch cần spawn = 1 + hệ số tăng
            int soLuongSpawn = 1 + heSoTangSoLuong;

            for (int j = 0; j < soLuongSpawn; j++)
            {
                int randomIndex = Random.Range(0, gameObjects.Length);
                Vector2 spawnPosition = new Vector2(Random.Range(-6f, 6f), transform.position.y);
                Instantiate(gameObjects[randomIndex], spawnPosition, Quaternion.identity);
            }

            Debug.Log($"🌠 Spawn {soLuongSpawn} thiên thạch!");

            // Sau 40 giây, xuất hiện thiên thạch siêu bự
            if (i >= 40f)
            {
                Vector2 pos = new Vector2(0f, transform.position.y);
                Instantiate(thienthachsieubu, pos, Quaternion.identity);
                timestop = true;  // Tạm dừng spawn thiên thạch nhỏ
                i = 0f;
                Debug.Log("🚀 Thiên thạch siêu bự xuất hiện!");
            }
        }
    }

    // Hàm được gọi từ script khác (ThienThachSieuBu) khi boss bị tiêu diệt
    public void Resumetime()
    {
        timestop = false;
        Debug.Log("⏱️ Tiếp tục spawn thiên thạch!");
    }
}
