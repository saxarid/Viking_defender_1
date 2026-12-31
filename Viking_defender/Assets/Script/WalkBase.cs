using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class WalkBase : MonoBehaviour
{
    public float speed = 5f;

    private Rigidbody2D rb;
    private Vector2 moveInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Start()
    {
        Debug.Log("ЗапустилСкрипт");
    }

    // Update is called once per frame
    void Update()
    {
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");
        moveInput.Normalize();
    }
    private void FixedUpdate()
    {
        rb.linearVelocity = moveInput * speed;
    }
}
