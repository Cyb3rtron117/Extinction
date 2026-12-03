using UnityEngine;

public class RaptorTurn : MonoBehaviour
{
    public GameObject raptor;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            raptor.transform.Rotate(0f, 180f, 0f);
        }
    }
}
