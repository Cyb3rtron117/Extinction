using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerManager : MonoBehaviour
{
    public bool leftPressed = false;
    public bool rightPressed = false;
    
    public Rigidbody2D rb;
    public Animator anim;
    public GameObject arm;

    public float jumpForce;
    [SerializeField] private bool isJumping = false;
    public bool falling = false;

    public float normalSpeed;
    public float movementSpeed;
    public float dashSpeed;
    public float dashTime;
    public const float maxDashTime = 3f;

    public float thrustTime = 1f;
    public float thrustForce;
    public Image thrustImage;

    private bool isRunning = false;

    public Image smallFuel;
    public Image bigFuel;
    public float fuelAmount;
    public const float maxFuel = 30f;

    public const float maxHealth = 100f;
    public float healthAmount;
    public Image healthImage;

    public float timer = 0.4f;
    public ParticleSystem thrustParticles;
    public ParticleSystem flamethrower;

    public AudioSource walkSound;    
    public AudioSource thruster;
    public AudioSource damage;
    public AudioSource resupplying;
    public AudioSource rocket;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fuelAmount = maxFuel;
        healthAmount = maxHealth;
        thrustParticles.enableEmission = false;
        flamethrower.enableEmission = false;
    }

    // Update is called once per frame
    void Update()
    {      
        if(healthAmount <= 0f)
        {
            SceneManager.LoadScene("Die");
        }

        if (Input.GetKey(KeyCode.A)) 
        {
            leftPressed = true;
        }
        else
        {
            leftPressed = false;
        }

        if (Input.GetKey(KeyCode.D))
        {
            rightPressed = true;
        }
        else
        {
            rightPressed = false;
        }    
        

        /*if (Input.GetKeyDown(KeyCode.H))
        {
            //thruster.Play();
            print("works");
            //walkSound.Play();
            rocket.Play();
        }
        else
        {
            //thruster.Stop();
            //rocket.Stop();
        }*/


        if (Input.GetKeyDown(KeyCode.Space) && !isJumping)
        {
            Jump();
            timer = 0.2f;
        }

        if (Input.GetKey(KeyCode.Space) && isJumping && thrustTime > 0f)
        {

            if (timer > 0.0000f)
            {
                timer -= Time.deltaTime;
            }
            else if (timer <= 0.00f)
            {
                Thrusting();                
            }            
        }

        if(!Input.GetKey(KeyCode.Space) || thrustTime <= 0.00f)
        {
            thrustParticles.enableEmission = false;

        }


        if (rb.linearVelocityY < -1f)
        {
            falling = true;
        }
        else
        {
            falling = false;
        }

            UpdateAnimations();        

        if (Input.GetKey(KeyCode.LeftShift) && dashTime > 0f && fuelAmount >0f)
        {
            Dash();
            anim.speed = 2;
            arm.GetComponent<arm>().armAnim.speed = 2;
        }
        else if (Input.GetKey(KeyCode.LeftShift) && dashTime <= 0f)
        {
            movementSpeed = normalSpeed;
            arm.GetComponent<arm>().armAnim.speed = 1;
            anim.speed = 1;
        }
        else
        {
            movementSpeed = normalSpeed;
            dashTime = maxDashTime;
            anim.speed = 1;
            arm.GetComponent<arm>().armAnim.speed = 1;
        }

        if(Input.GetMouseButton(1) && fuelAmount > 0f)
        {
            flamethrower.enableEmission = true;
            fuelAmount -= Time.deltaTime;
            fuelAmount -= Time.deltaTime;
        }
        else
        {
            flamethrower.enableEmission = false;
        }

            Clamping();
    }

    private void FixedUpdate()
    {
        if (leftPressed)
        {
            //rb.AddForce(Vector2.left*10,ForceMode2D.Force);
            rb.linearVelocityX = -movementSpeed;
            isRunning = true;
            transform.localScale = new Vector3(-1f, 1f, 1f);
        }
        if (rightPressed)
        {
            //rb.AddForce(Vector2.right*10,ForceMode2D.Force);
            rb.linearVelocityX = movementSpeed;
            isRunning = true;
            transform.localScale = new Vector3 (1f, 1f, 1f);
        }

        if ((!leftPressed && !rightPressed) || (leftPressed && rightPressed))
        {
            rb.linearVelocityX = 0f;
            isRunning = false;
            //walkSound.Stop();
        }

        UpdateFuel();

    }

    void Jump()
    {
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        isJumping = true;
    }

    void Thrusting()
    {
        rb.AddForce(Vector2.up * thrustForce, ForceMode2D.Force);
        thrustTime -= Time.deltaTime;
        thrustParticles.enableEmission = true;
        //rocket.Play();
    }

    void Dash()
    {
        movementSpeed = dashSpeed;
        dashTime -= Time.deltaTime;
        fuelAmount -= Time.deltaTime;
        
    }

    void UpdateFuel()
    {
        bigFuel.fillAmount = (fuelAmount/maxFuel);
        smallFuel.fillAmount = (dashTime / maxDashTime);
        thrustImage.fillAmount = (thrustTime / 1);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Terrain")
        {
            isJumping = false;
            thrustTime = 1f;
            return;
        }        
    }

    void UpdateAnimations ()
    {
        anim.SetBool("isRunning", isRunning);
        anim.SetBool("isJumping", isJumping);
        arm.GetComponent<arm>().UpdateArmAnimation(isRunning, isJumping);
    }


    public void TakeDamage(int amount)
    {
        healthAmount -= amount;
        healthImage.fillAmount = (healthAmount/maxHealth);
        damage.pitch = Random.Range(0.8f, 1f);
        damage.Play();
    }

    void Clamping()
    {
        rb.linearVelocityY = Mathf.Clamp(rb.linearVelocityY, -30f, 17f);
    }

    public void WalkSound()
    {
        walkSound.Play();
    }

    public void Resupply()
    {
        healthAmount = 100f;
        fuelAmount = maxFuel;
        healthImage.fillAmount = (healthAmount / maxHealth);
        resupplying.Play();
    }

}
