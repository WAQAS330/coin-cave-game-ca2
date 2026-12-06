using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 4f;
    public GameManager gameManager;

    Rigidbody2D rb;
    Vector2 move;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        move = Vector2.zero;

        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
        {
            move.y = 1;
        }
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
        {
            move.y = -1;
        }
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
        {
            move.x = -1;
        }
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
        {
            move.x = 1;
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = move.normalized * speed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            gameManager.AddCoin();
            Destroy(other.gameObject);
        }

        if (other.CompareTag("Spike"))
        {
            gameManager.EndGame("spike");
        }

        if (other.CompareTag("Exit"))
        {
            if (GameManager.coins > 0)
            {
                gameManager.EndGame("win");
            }
            else
            {
                gameManager.infoText.text = "The door is locked. Get a coin first!";
            }
        }
    }
}
