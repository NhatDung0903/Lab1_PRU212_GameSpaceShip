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

    [Header("Tăng độ khó")]
    public static int heSoTangSoLuong = 1;  // hệ số tăng số lượng thiên thạch
    public int maxSpawnPerWave = 6;        // giới hạn tối đa thiên thạch mỗi đợt

    void Awake()
    {
        timer = spawnInterval; // Spawn ngay khi bắt đầu
    }

    void Update()
    {
        // Nếu đang tạm dừng (Boss đang còn sống) thì không spawn
        if (timestop) return;

        timer += Time.deltaTime;
        i += Time.deltaTime;

        // Khi đến thời điểm spawn
        if (timer >= spawnInterval)
        {
            timer = 0f;

            // Số lượng thiên thạch = 1 + hệ số tăng
            int soLuongSpawn = Mathf.Clamp(0 + heSoTangSoLuong, 1, maxSpawnPerWave);

            for (int j = 0; j < soLuongSpawn; j++)
            {
                int randomIndex = Random.Range(0, gameObjects.Length);
                Vector2 spawnPosition = new Vector2(Random.Range(-6f, 6f), transform.position.y);
                Instantiate(gameObjects[randomIndex], spawnPosition, Quaternion.identity);
            }

            Debug.Log($"🌠 Spawn {soLuongSpawn} thiên thạch nhỏ (x{heSoTangSoLuong})!");

            // Sau 40 giây → spawn thiên thạch siêu bự
            if (i >= 40f)
            {
                Vector2 pos = new Vector2(0f, transform.position.y);
                Instantiate(thienthachsieubu, pos, Quaternion.identity);
                timestop = true;  // Tạm dừng spawn nhỏ
                i = 0f;
                Debug.Log("🚀 Thiên thạch siêu bự xuất hiện!");
            }
        }
    }

    // ⚡ Hàm này được gọi từ thienthachdichuyen.cs khi Boss bị phá hủy
    public void Resumetime()
    {
        timestop = false;
        heSoTangSoLuong += 1; // ✅ Mỗi lần Boss bị phá → tăng thêm 1 thiên thạch mỗi đợt
        Debug.Log($"⏱️ Tiếp tục spawn! Số lượng thiên thạch mỗi đợt tăng lên: {1 + heSoTangSoLuong}");
    }
}
