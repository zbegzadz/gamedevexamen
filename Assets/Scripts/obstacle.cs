using UnityEngine;

public class obstacle : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public float moveSpeed = 10f;
    public float despawnZ = -10f;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.back * moveSpeed * Time.deltaTime;
        if (transform.position.z < despawnZ)
        {
            ScoreManager.instance.AddScore(1);
            Destroy(gameObject);
        }
    }
}
