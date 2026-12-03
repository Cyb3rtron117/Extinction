using UnityEngine;

public class BigOneTurn : MonoBehaviour
{
    public GameObject BigOne;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            BigOne.transform.Rotate(0f, 180f, 0f);
        }
    }
}
