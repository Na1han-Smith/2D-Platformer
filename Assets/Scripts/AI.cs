using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering.Universal;

public class AI : MonoBehaviour
{
    public Rigidbody2D rb;
    public float speed;
    public Animator anim;
    private RaycastHit2D ray;
    private RaycastHit2D rayLight;
    public Vector3 groundCheckOffset;
    private int animationDuration;
    SpriteRenderer spriteAnimation;
    public GameObject player;
    public Light2D lightSource;


    private enum AIState
    {
        Idle,
        PatrolRight,
        PatrolLeft
    }


    void Start()
    {
        isCurrentStateDone = true;  // no state is running
    }

    void Update()
    {
        
    }

    // FixedUpdate is called at a constant 50FPS to match the physics engine
    private void FixedUpdate()
    {
        spriteAnimation = GetComponent<SpriteRenderer>();
        if (isCurrentStateDone)
        {
            // 0= Idle, 1= PatrolRight, 2= PatrolLeft
            currentState = (AIState)Random.Range(0, 3);
            // Debug.Log(currentState);
            StartCoroutine(ExecuteState());
        }
        rayLight = Physics2D.Raycast(this.transform.position, Vector2.left, 3f, LayerMask.GetMask("Player"));
        Debug.Log(rayLight.distance);
    }

    private AIState currentState;
    private bool isCurrentStateDone;

    IEnumerator ExecuteState()
    {
        switch (currentState)
        {
            case AIState.Idle:
                StartCoroutine(Idle());
                break;

            case AIState.PatrolRight:
                StartCoroutine(PatrolRight());
                break;

            case AIState.PatrolLeft:
                StartCoroutine(PatrolLeft());
                break;
        }
        yield return null;
    }

    IEnumerator Idle()
    {
        isCurrentStateDone = false;  // state is now running
        anim.SetBool("isRunning", false);
        rb.velocity = Vector2.zero;
        animationDuration = Random.Range(1, 5);
        yield return new WaitForSeconds(animationDuration);  // idle for 3 seconds
        isCurrentStateDone = true;
    }

    IEnumerator PatrolRight()
    {
        isCurrentStateDone = false;  // state is now running
        float patrolDuration = 0;
        anim.SetBool("isRunning", true);
        spriteAnimation.flipX = false;
        animationDuration = Random.Range(1, 5);
        while (patrolDuration <= animationDuration)  // run for 3 seconds
        {
            rb.velocity = new Vector2(speed, rb.velocity.y);
            patrolDuration += Time.deltaTime;
            ray = Physics2D.Raycast(this.transform.position + groundCheckOffset, Vector2.down, 3f, LayerMask.GetMask("Platforms"));
            Debug.DrawRay(this.transform.position + groundCheckOffset, Vector2.down, Color.red);
         
            try
            {
                if (ray.collider.name != "Platforms") { }
            }
            catch (System.NullReferenceException e)
            {
                if (e != null)
                {
                    break;
                }
            }
            yield return null;
        }
        isCurrentStateDone = true;  // state has finished
    }

    IEnumerator PatrolLeft()
    {
        isCurrentStateDone = false;  // state is now running
        float patrolDuration = 0;
        anim.SetBool("isRunning", true);
        spriteAnimation.flipX = true;
        animationDuration = Random.Range(1, 5);
        while (patrolDuration <= animationDuration)  // run for 3 seconds
        {
            rb.velocity = new Vector2(-1 * speed, rb.velocity.y);
            patrolDuration += Time.deltaTime;
            ray = Physics2D.Raycast(this.transform.position - groundCheckOffset, Vector2.down, 3f, LayerMask.GetMask("Platforms"));
            Debug.DrawRay(this.transform.position - groundCheckOffset, Vector2.down, Color.red);

            try
            {
                if (ray.collider.name != "Platforms") { }
            }
            catch (System.NullReferenceException e)
            {
                if (e != null)
                {
                    break;
                }
            }
            yield return null;
        }
        isCurrentStateDone = true;  // state has finished
    }
}
