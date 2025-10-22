using UnityEngine;

public class starxuathien : MonoBehaviour
{
    public GameObject star;   // Prefab ngôi sao
    public float timer = 5f;  // Thời gian giữa các lần spawn

    void Update()
    {
        // Đếm ngược thời gian
        timer -= Time.deltaTime;

        // Khi hết thời gian → spawn ngôi sao mới
        if (timer <= 0f)
        {
            // Tạo ngôi sao tại vị trí ngẫu nhiên theo trục X
            Instantiate(star, new Vector3(Random.Range(-6f, 6f), transform.position.y, 0f), Quaternion.identity);

            // Reset bộ đếm để spawn tiếp
            timer = 5f;
        }
    }
}
