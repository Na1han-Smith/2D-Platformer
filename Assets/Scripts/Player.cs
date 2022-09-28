using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.Experimental.Rendering.Universal;

public class Player : MonoBehaviour
{
    SpriteRenderer spriteAnimation;
    public float playerSpeed;
    public float jumpForce;
    public Rigidbody2D rb;
    public Animator anim;
    private float direction;
    private float thrust;
    private int moneyCollected = 0;
    public TextMeshProUGUI moneyTextUI;
    public List<GameObject> Health = new List<GameObject>();
    public GameObject GameoverPanel;
    public GameObject BoostPanel;
    public AudioSource audioSourceSFX;
    public AudioClip hurtSFX;
    public AudioClip activateSFX;
    private int speedBoost;
    public AudioClip jumpSFX;

    // Start is called before the first frame update
    void Start()
    {
        GameoverPanel.gameObject.SetActive(false);
        BoostPanel.gameObject.SetActive(false);
        moneyTextUI.text = "0";
    }

    // Update is called once per frame
    void Update()
    {
        direction = Input.GetAxis("Horizontal");
        thrust = Input.GetAxis("Jump");
    }

    // FixedUpdate is called at a constant 50FPS to match the physics engine
    private void FixedUpdate()
    {
        spriteAnimation = GetComponent<SpriteRenderer>();

        anim.SetBool("isJumping", false);
        anim.SetBool("isRunning", false);
        spriteAnimation.flipX = false;

        // If player moving right = 1
        if (direction > 0)
        {
            // If true, add the direction value to the player's current position value
            // We only add the direction value to the x component of our Vector3
            rb.velocity = new Vector2(direction * playerSpeed, rb.velocity.y);
            // Change to running state
            anim.SetBool("isRunning", true);
        }
        // If player moving left = -1
        if (direction < 0)
        {
            // If true, add the direction value to the player's current position value
            // We only add the direction value to the x component of our Vector3
            rb.velocity = new Vector2(direction * playerSpeed, rb.velocity.y);
            // Change to running state
            anim.SetBool("isRunning", true);
            spriteAnimation.flipX = true;
        }
        // If jump is 1, player is jumping
        if (thrust > 0)
        {
            jump();
        }

        // Handles animation for jumping and player movement
        void jump()
        {
            // Cast an invisible ray from the center of the Player object
            RaycastHit2D ray = Physics2D.Raycast(this.transform.position, Vector2.down, Mathf.Infinity, LayerMask.GetMask("Platforms"));
            if (ray.distance < 1.22 & ray.distance > 0)
            {
                // Change to jumping state
                anim.SetBool("isJumping", true);
                // Add force to player
                rb.AddForce(new Vector2(0, thrust * jumpForce), ForceMode2D.Impulse);
                audioSourceSFX.PlayOneShot(jumpSFX);
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Money")
        {
            moneyCollected += 1;
            Destroy(collision.gameObject);
            moneyTextUI.text = moneyCollected.ToString();
        }
        if (collision.gameObject.tag == "EndOfTheWorld" || collision.gameObject.tag == "AI")
        {
            if (Health.Count > 0)
            {
                Destroy(Health[Health.Count - 1]);
                Health.RemoveAt(Health.Count - 1);
                audioSourceSFX.clip = hurtSFX;
                audioSourceSFX.Play();
            }
            if (Health.Count == 0)
            {
                Debug.Log("GameOver");
                GameoverPanel.gameObject.SetActive(true);
            }
        }
        if (collision.gameObject.tag == "SpeedBoost")
        {
            speedBoost = Random.Range(3, 6);
            StartCoroutine(boost());
        }
    }
    IEnumerator boost()
    {
        Debug.Log("speed boost active");
        audioSourceSFX.clip = activateSFX;
        audioSourceSFX.Play();
        BoostPanel.gameObject.SetActive(true);
        float boostCounter = 0;
        while (boostCounter <= speedBoost)
        {
            playerSpeed = 9;
            boostCounter += Time.deltaTime;
            yield return null;
        }
        playerSpeed = 5;
        BoostPanel.gameObject.SetActive(false);
        Debug.Log("speed boost depleted");
    }
}
