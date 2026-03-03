using UnityEngine;
using UnityEngine.SceneManagement;

public class RocketController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public float speed = 10f;
    public float targetDistance = 100f;

    private float distanceTravelled = 0f;
    private bool gameEnded = false;

    void Update()
    {
        if (gameEnded) return;

        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(moveX, 0, moveZ) * speed * Time.deltaTime;
        transform.Translate(move);

        distanceTravelled += speed * Time.deltaTime;

        if (distanceTravelled >= targetDistance)
        {
            WinGame();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            LoseGame();
        }
    }

    void WinGame()
    {
        gameEnded = true;
        SceneManager.LoadScene("WinScene");
    }

    void LoseGame()
    {
        gameEnded = true;
        SceneManager.LoadScene("LoseScene");
    }
}