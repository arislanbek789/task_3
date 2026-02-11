using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 10f;
    public bool isPlayerA = false;
    public GameObject circle;

    private Rigidbody2D rb;
    private Vector2 playerMovement;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (isPlayerA)
            PaddleAController();
        else
            PaddleBController();
    }

    void PaddleAController()
    {
        float input = Input.GetAxis("Vertical");
        playerMovement = new Vector2(0f, input);
    }

    void PaddleBController()
    {
        float circleY = circle.transform.position.y;
        float paddleY = transform.position.y;

        if (circleY > paddleY + 0.5f)
            playerMovement = Vector2.up;
        else if (circleY < paddleY - 0.5f)
            playerMovement = Vector2.down;
        else
            playerMovement = Vector2.zero;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = playerMovement * speed;
    }
}