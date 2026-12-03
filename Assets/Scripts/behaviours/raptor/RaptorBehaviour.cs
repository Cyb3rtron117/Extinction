using UnityEditor;
using UnityEngine;

public class RaptorBehaviour : MonoBehaviour //RAPTOR BEHAVIOUR SCRIPT
{     
    public float health = 20f;

    public Animator anim;

    public bool isAttacking = false;
    public bool isRunning = false;
    public bool isWalking = false;
    public bool jumping = false;

    public Transform WallDetectObj;
    public Transform EdgeDetectionObj;
    public Transform jumpDetectObj;
    public LayerMask terrainLayer;

    public int jumpForce;
    public int runJump;
    public int normalJump;

    public Rigidbody2D rb;

    public float timer = 4f;
    public int decision;

    public AudioSource attackSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        jumpForce = normalJump;
    }

    // Update is called once per frame
    void Update()
    {
        UpdateAnimations();

        if (health <= 0f)
        {
            Scoring.dinoCount -= 1;
            Destroy(gameObject);
        }

        if(isRunning == false)
        {
            Decision();
        }
        
        
        Move();        

        RaycastHit2D wallInfo = Physics2D.Raycast(WallDetectObj.position, Vector2.left, 0.5f,terrainLayer);
        Debug.DrawRay(WallDetectObj.position, Vector2.left * 0.5f, Color.red);        

        if (wallInfo == true)
        {
            //print("colliding");
            transform.Rotate(0f, 180f, 0f);
        }

        RaycastHit2D jumpInfo = Physics2D.Raycast(jumpDetectObj.position, Vector2.down, 2f,terrainLayer);
        Debug.DrawRay(jumpDetectObj.position, Vector2.down * 2f, Color.green);

        if (jumpInfo == true && jumping == false && isWalking == true)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            jumping = true;
        }

        RaycastHit2D colliderInfo = Physics2D.Raycast(EdgeDetectionObj.position, Vector2.down, 3f, terrainLayer);
        Debug.DrawRay(EdgeDetectionObj.position, Vector2.down * 3f, Color.cyan);

        if (colliderInfo == false && jumping == false)
        {
            //print("edge");
            transform.Rotate(0f, 180f, 0f);
        }

        Clamping();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            isAttacking = true;
            collision.gameObject.GetComponent<PlayerManager>().TakeDamage(15);            
        }

        if (collision.gameObject.tag == "Terrain")
        {
            jumping = false;
        }
    }    

    private void Move()
    {       
        if (isWalking == true)
        {
            transform.Translate(Vector3.left * 2f * Time.deltaTime);
        }
        if (isRunning == true)
        {
            transform.Translate(Vector3.left * 6f * Time.deltaTime);
        }
        if(isRunning == false && isWalking == false)
        {
            rb.linearVelocityX = 0f;
        }
    }

    public void TakeDamage(float amount)
    {
        health -= amount;
    }

    void UpdateAnimations()
    {        
        anim.SetBool("isWalking", isWalking);
        anim.SetBool("isRunning", isRunning);
        anim.SetBool("isAttacking", isAttacking);
    }

    void Decision()
    {
        if (isRunning == false)
        {
            if (timer >= 4f)
            {
                decision = Random.Range(1, 3);
                timer = 0f;

                int turn = Random.Range(1, 5);
                if (turn == 1)
                {
                    turn = 0;
                    transform.Rotate(0f, 180f, 0f);
                }
            }
            else
            {
                timer += Time.deltaTime;
            }

            if (decision == 1)
            {
                isWalking = false;
            }
            else
            {
                isWalking = true;
            }

            
        }
    }

    public void notAttack()
    {
        isAttacking = false;
    }
    public void StartRun()
    {
        isRunning = true;
        isWalking = false;
        jumpForce = runJump;
    }
    public void StopRun()
    {
        isRunning = false;
        jumpForce = normalJump;
    }

    void Clamping()
    {
        rb.linearVelocityY = Mathf.Clamp(rb.linearVelocityY, -8f, 8f);
        rb.linearVelocityX = Mathf.Clamp(rb.linearVelocityX, -7f, 7f);
    }

    public void PlayAttackSound()
    {
        attackSound.volume = Random.Range(0.2f, 0.5f);
        attackSound.pitch = Random.Range(1f, 1.3f);
        attackSound.Play();
    }

    public void StopAttackSound()
    {
        attackSound.Stop();
    }
}
