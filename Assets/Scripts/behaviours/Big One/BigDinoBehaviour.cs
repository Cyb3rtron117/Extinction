using UnityEditor;
using UnityEngine;

public class BigDinoBehaviour : MonoBehaviour //COMPY BEHAVIOUR SCRIPT
{     
    public float health = 100f;

    public Animator anim;

    public bool isAttacking = false;
    public bool isWalking = false;

    public bool playerNear = false;

    public Transform WallDetectObj;
    public Transform EdgeDetectionObj;
    public LayerMask terrainLayer;

    public Rigidbody2D rb;

    public float timer = 4f;
    public int decision;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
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
        if (playerNear == false)
        {
            Decision();
        } 
        
        Move();        

        RaycastHit2D wallInfo = Physics2D.Raycast(WallDetectObj.position, Vector2.down, 4f,terrainLayer);
        Debug.DrawRay(WallDetectObj.position, Vector2.down * 4f, Color.red);        

        if (wallInfo == true)
        {
            //print("colliding");
            transform.Rotate(0f, 180f, 0f);
        }


        RaycastHit2D colliderInfo = Physics2D.Raycast(EdgeDetectionObj.position, Vector2.down, 2f, terrainLayer);
        Debug.DrawRay(EdgeDetectionObj.position, Vector2.down * 2f, Color.cyan);

        if (colliderInfo == false)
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
            collision.gameObject.GetComponent<PlayerManager>().TakeDamage(25);            
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            playerNear = true;
            isWalking = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            playerNear = false;
        }
    }

    private void Move()
    {       
        if (isWalking == true)
        {
            transform.Translate(Vector3.left * 6f * Time.deltaTime);
        }
        
        if(isWalking == false)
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
    }

    void Decision()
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


    void Clamping()
    {
        rb.linearVelocityY = Mathf.Clamp(rb.linearVelocityY, -8f, 8f);
        rb.linearVelocityX = Mathf.Clamp(rb.linearVelocityX, -7f, 7f);
    }
        
}
