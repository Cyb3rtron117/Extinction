using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public int startPoint;
    public float speed;
    public Transform[] points;
    private int pos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position = points[startPoint].position;
    }

    // Update is called once per frame
    void Update()
    {
        if(Vector2.Distance(transform.position, points[pos].position) < 0.2f)
        {
            pos++;
            if(pos == points.Length)
            {
                pos = 0;
            }
        }

        transform.position = Vector2.MoveTowards(transform.position, points[pos].position, speed * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            collision.transform.SetParent(transform);
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            collision.transform.SetParent(null);
        }
    }
}
