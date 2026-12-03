using UnityEngine;

public class spikes : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            collision.gameObject.GetComponent<PlayerManager>().TakeDamage(20);
        }
        if (collision.gameObject.tag == "thermite")
        {
            collision.gameObject.GetComponent<Thermite>().ExplodeAnim();
        }
    }
}
