using UnityEngine;

// 1. Đổi tên class cho đúng chuẩn C# (viết hoa chữ cái đầu)
public class Star : MonoBehaviour
{
    public float speed = 5f;

    // 2. Không cần biến 'coinObject' nữa. 
    // Script sẽ tự điều khiển chính cái GameObject mà nó được gắn vào.

    void Start()
    {
        // Bạn có thể thêm code khởi tạo nếu cần
    }

    // Update is called once per frame
    void Update()
    {
        // 3. Dùng 'transform' (chính là transform của object này)
        // thay vì 'coinObject.transform'
        transform.Translate(Vector2.down * speed * Time.deltaTime);

        // 4. Kiểm tra vị trí của chính nó
        if (transform.position.y < -6f)
        {
            // 5. Tự hủy chính nó (hủy GameObject mà script này gắn vào)
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // 6. Tự hủy chính nó khi va chạm Player
            Destroy(gameObject);

            // Thường thì bạn sẽ muốn thêm điểm cho người chơi ở đây
            // ví dụ: ScoreManager.Instance.AddScore(10);
        }
    }
}