using UnityEngine;

public class Shooting : MonoBehaviour
{    
    public Transform spawnPos;
    public GameObject bulletPrefab;
    private float Bulletinterval = 0.5f;
    private float BulletTracker = 0.5f;
    public AudioSource cannonSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButton(0))
        {
            Shoot();
            //Debug.Log("Player is shooting");
        }

        else if(BulletTracker < 0.5f)
        {
            BulletTracker += Time.deltaTime;
        }
    }

    void Shoot()
    {
        if (BulletTracker >= Bulletinterval)
        {
            GameObject tempBullet = Instantiate(bulletPrefab, spawnPos.position, Quaternion.identity);
            tempBullet.GetComponent<Rigidbody2D>().linearVelocity = arm.shootDirection * 3f;
            BulletTracker = 0;
            cannonSound.Play();
        }
        else
        {
            BulletTracker += Time.deltaTime;
        }
    }
}
