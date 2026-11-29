using UnityEngine;

public class PlayerMovement2D : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 3f;
    public bool canMove = true;

    private Rigidbody2D rb;
    private float moveInp;

    void Awake() {
        rb = GetComponent<Rigidbody2D>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!canMove)
        {
            moveInp = 0f;
            return;
        }

        moveInp = Input.GetAxisRaw("Horizontal");
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInp * speed, rb.linearVelocity.y);
    }

}
