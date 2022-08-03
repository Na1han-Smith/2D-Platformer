using UnityEngine;

public class Player : MonoBehaviour
{
    public float playerSpeed;
    public Rigidbody2D rb;
    public Animator anim;
    private float direction;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    // FixedUpdate is called at a constant 50FPS to match the physics engine
    private void FixedUpdate()
    {
        direction = Input.GetAxis("Horizontal");

        // If player moving right = 1
        if (direction > 0)
        {
            // If true, add the direction value to the player's current position value
            // We only add the direction value to the x component of our Vector3
            rb.velocity = new Vector2(direction * playerSpeed, 0);
            // Change to running state
            anim.SetBool("isRunning", true);
        }
        // If player moving left = -1
        if (direction < 0)
        {
            // If true, add the direction value to the player's current position value
            // We only add the direction value to the x component of our Vector3
            rb.velocity = new Vector2(direction * playerSpeed, 0);
            // Change to running state
            anim.SetBool("isRunning", true);
        }
    }
}
