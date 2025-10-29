using System.Collections; // Cần thêm thư viện này để dùng Coroutine
using UnityEngine;

public class SpawnDan : MonoBehaviour
{
    [SerializeField] private GameObject danPrefab;
    public float spawnInterval = 0.4f;
    public float spawnOffsetY = 1.0f;

    // Start được gọi một lần khi bắt đầu
    void Start()
    {
        // Bắt đầu chạy vòng lặp spawn
        StartCoroutine(SpawnRoutine());
    }

    // Một Coroutine (IEnumerator) có thể "tạm dừng"
    IEnumerator SpawnRoutine()
    {
        // Vòng lặp này sẽ chạy mãi mãi (chừng nào object còn active)
        while (true)
        {
            // 1. Tạo vị trí
            Vector2 spawnPosition = new Vector2(transform.position.x, transform.position.y + spawnOffsetY);

            // 2. Spawn đạn
            Instantiate(danPrefab, spawnPosition, Quaternion.identity);

            // 3. Tạm dừng Coroutine này trong 'spawnInterval' giây
            yield return new WaitForSeconds(spawnInterval);

            // 4. Hết thời gian chờ, vòng lặp while(true) chạy lại từ đầu
        }
    }


}