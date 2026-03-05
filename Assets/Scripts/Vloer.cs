using UnityEngine;

public class Vloer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public float scrollSpeed = 10f;
    public float tileLength = 40f;

    void Start()
    {

    }
    void Update()
    {
        // Beweeg vloer naar beneden
        transform.position += Vector3.back * scrollSpeed * Time.deltaTime;

        // Als hij volledig uit beeld is
        if (transform.position.z <= -tileLength)
        {
            ResetTile();
        }
    }

    void ResetTile()
    {
        // Spring 2 tiles vooruit (omdat je 2 tiles gebruikt)
        transform.position += new Vector3(0, 0, tileLength * 2);
    }
}