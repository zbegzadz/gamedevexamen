using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject obstaclePrefab;
    public float spawnInterval = 2f;
    public float minSpawnInterval = 0.5f;
    public float difficultyIncreaseRate = 0.1f;
    public float xRange = 20f;
    private float timer;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnObstacle();
            timer = 0f;
        }

        // Moeilijkheid verhogen
        if (spawnInterval > minSpawnInterval)
        {
            spawnInterval -= difficultyIncreaseRate * Time.deltaTime;
        }
    }

    void SpawnObstacle()
    {
        float randomX = Random.Range(-xRange, xRange);

        Vector3 spawnPosition = new Vector3(randomX, 0f, transform.position.z);

        Instantiate(obstaclePrefab, spawnPosition, Quaternion.identity);
    }
}