using UnityEngine;
using UnityEngine.SceneManagement;

public class RocketController : MonoBehaviour
{
    public float speed = 10f;
    public float targetDistance = 2000f;

    public float xLimit = 20f;
    public float zMin = -10f;
    public float zMax = 10f;

    private float distanceTravelled = 0f;
    private bool gameEnded = false;
    private Rigidbody rb;
    private Vector3 movement;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (gameEnded) return;

        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        movement = new Vector3(moveX, 0f, moveZ).normalized;

        distanceTravelled += speed * Time.deltaTime;

        if (distanceTravelled >= targetDistance)
        {
            WinGame();
        }
    }

    void FixedUpdate()
    {
        if (gameEnded) return;

        Vector3 newPosition = rb.position + movement * speed * Time.fixedDeltaTime;

        // Grenzen toepassen
        newPosition.x = Mathf.Clamp(newPosition.x, -xLimit, xLimit);
        newPosition.z = Mathf.Clamp(newPosition.z, zMin, zMax);

        rb.MovePosition(newPosition);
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