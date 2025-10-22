using TMPro;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D Rigidbody2D;
    private float traiphai;
    private float lenxuong;

    [Header("Cấu hình di chuyển")]
    public float speed = 5f;

    [Header("Cấu hình máu")]
    public ThanhMau thanhmau;
    public float thanhmauhientai;
    public float thanhmauToiDa = 100f;

    [Header("Giao diện & Điểm số")]
    public TextMeshProUGUI textScore;

    [Header("Cấu hình đạn")]
    public GameObject danprefap;      // Prefab viên đạn
    public Transform firePoint;       // Vị trí bắn
    public float fireRate = 0.25f;    // Tốc độ bắn
    private float fireTimer;          // Bộ đếm thời gian bắn

    [Header("Sát thương")]
    public float damebonus = 1f;
    public float damehientai;

    void Start()
    {
        Rigidbody2D = GetComponent<Rigidbody2D>();
        thanhmauhientai = thanhmauToiDa;
        damehientai = 5f;

        if (firePoint == null)
        {
            // Nếu chưa có FirePoint thì tự tạo
            GameObject fire = new GameObject("FirePoint");
            fire.transform.parent = transform;
            fire.transform.localPosition = new Vector3(0, 0.8f, 0);
            firePoint = fire.transform;
        }
    }

    void Update()
    {
        // Di chuyển
        traiphai = Input.GetAxis("Horizontal");
        lenxuong = Input.GetAxis("Vertical");
        Rigidbody2D.linearVelocity = new Vector2(traiphai * speed, lenxuong * speed);

        // Bắn đạn (chỉ 1 viên)
        fireTimer += Time.deltaTime;
        if (Input.GetKey(KeyCode.Space) && fireTimer >= fireRate)
        {
            fireTimer = 0f;
            ShootSingle();
        }
    }

    void ShootSingle()
    {
        Instantiate(danprefap, firePoint.position, firePoint.rotation);
    }

    public void TakeDame(float dame)
    {
        thanhmauhientai -= dame;
        thanhmau.capnhatthanhmau(thanhmauhientai, thanhmauToiDa);
        if (thanhmauhientai <= 0)
        {
            Destroy(gameObject);
            FindObjectOfType<GameOverMenu>().showGameOverScreen(int.Parse(textScore.text));
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("star"))
        {
            int score = int.Parse(textScore.text);
            score += 1;
            textScore.text = score.ToString();

            // Tăng damage mỗi khi ăn sao
            damehientai += damebonus;

            Destroy(collision.gameObject);
        }
    }

    void LateUpdate()
    {
        Vector3 currentPosition = transform.position;
        float clampedX = Mathf.Clamp(currentPosition.x, -7.5f, 7.5f);
        float clampedY = Mathf.Clamp(currentPosition.y, -4.5f, 4.5f);
        transform.position = new Vector3(clampedX, clampedY, currentPosition.z);
    }
}
