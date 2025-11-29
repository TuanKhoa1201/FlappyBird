using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipePrefab;
    public float spawnInterval = 2f;
    public float maxGapOffset = 2f;

    private bool hasStarted = false;

    void Update()
    {
        // Kiểm tra khi nào game bắt đầu để bắt đầu spawn pipe
        if (!hasStarted && GameManager.instance != null && GameManager.instance.HasGameStarted())
        {
            hasStarted = true;
            InvokeRepeating(nameof(SpawnPipe), 1f, spawnInterval);
        }
    }

    void SpawnPipe()
    {
        float gapOffsetY = Random.Range(-maxGapOffset, maxGapOffset);
        Vector3 spawnPos = new Vector3(transform.position.x, gapOffsetY, 0);
        Instantiate(pipePrefab, spawnPos, Quaternion.identity);
    }
}
