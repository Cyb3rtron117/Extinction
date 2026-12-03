using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Thermite : MonoBehaviour
{
    public Animator anim;
    public Rigidbody2D rb;

    public Tilemap ground;
    public TileBase burnt;
    public TileBase grass;

    public Tilemap top;
    private void Awake()
    {
        ground = GameObject.FindGameObjectWithTag("Terrain").GetComponent<Tilemap>();
        top = GameObject.FindGameObjectWithTag("topTerrain").GetComponent<Tilemap>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, 5);
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocityX = Mathf.Clamp(rb.linearVelocityX, -40, 40);
        rb.linearVelocityY = Mathf.Clamp(rb.linearVelocityY, -40, 40);
    }    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "raptor")
        {
            collision.gameObject.GetComponent<RaptorBehaviour>().TakeDamage(10f);
            gameObject.GetComponent<Collider2D>().enabled = false;
            
            Explode();
        }

        if (collision.gameObject.tag == "compy")
        {
            collision.gameObject.GetComponent<CompyBehaviour>().TakeDamage(10f);
            gameObject.GetComponent<Collider2D>().enabled = false;
            
            Explode();
        }

        if (collision.gameObject.tag == "Terrain")
        {
            Explode();
        }

        if(collision.gameObject.tag == "tree")
        {
            Destroy(collision.gameObject);
            Explode();
        }
    }

    public void Delete()
    {
        Destroy(gameObject);
    }

    public void Explode()
    {
        for (int y = -1; y <= 1; y++)
        {
            for (int x = -1; x <= 1; x++)
            {
                //print("x is " + x + "y is " + y);
                Vector3 checkPos = new Vector3((transform.position.x + x), (transform.position.y + y), 0);
                //print(checkPos);

                Vector3Int cellPosition = ground.WorldToCell(checkPos);

                // Get the tile at the current cell
                TileBase currentGroundTile = ground.GetTile(cellPosition);

                if (currentGroundTile == grass)
                {
                    ground.SetTile(cellPosition, burnt);
                    tileCounter.grassCount -= 1;
                }

                top.SetTile(cellPosition, null);
            }
        }

        ExplodeAnim();
    }
    public void ExplodeAnim()
    {
        anim.SetBool("explode", true);
    }
}
