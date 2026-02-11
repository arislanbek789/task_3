using UnityEngine;
using UnityEngine.UI;

public class BallController : MonoBehaviour
{
    public float initialSpeed = 10f;
    public float speedIncrease = 0.2f;
    public Text playerText;
    public Text opponentText;

    private int hitCounter;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Invoke(nameof(StartBall), 2f);
    }

    void FixedUpdate()
    {
        float currentSpeed = initialSpeed + (speedIncrease * hitCounter);
        rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity, currentSpeed);
    }

    void StartBall()
    {
        float randomY = Random.Range(-0.5f, 0.5f);
        float currentSpeed = initialSpeed + (speedIncrease * hitCounter);
        rb.linearVelocity = new Vector2(-1f, randomY) * currentSpeed;
    }

    void RestartBall()
    {
        rb.linearVelocity = Vector2.zero;
        transform.position = Vector2.zero;
        hitCounter = 0;
        Invoke(nameof(StartBall), 2f);
    }

    void PlayerBounce(Transform obj)
    {
        hitCounter++;

        Vector2 ballPosition = transform.position;
        Vector2 playerPosition = obj.position;

        float xDirection = transform.position.x > 0 ? -1f : 1f;

        float yDirection = 
            (ballPosition.y - playerPosition.y) /
            obj.GetComponent<Collider2D>().bounds.size.y;

        if (yDirection == 0f)
            yDirection = 0.25f;

        float currentSpeed = initialSpeed + (speedIncrease * hitCounter);
        rb.linearVelocity = new Vector2(xDirection, yDirection) * currentSpeed;
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.name == "PaddleA" || other.gameObject.name == "PaddleB")
            PlayerBounce(other.transform);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (transform.position.x > 0)
        {
            RestartBall();
            opponentText.text = (int.Parse(opponentText.text) + 1).ToString();
        }
        else if (transform.position.x < 0)
        {
            RestartBall();
            playerText.text = (int.Parse(playerText.text) + 1).ToString();
        }
    }
}
