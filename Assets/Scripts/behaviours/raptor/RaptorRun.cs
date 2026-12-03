using UnityEngine;

public class RaptorRun : MonoBehaviour
{
    public GameObject raptor;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            raptor.GetComponent<RaptorBehaviour>().StartRun();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            raptor.GetComponent<RaptorBehaviour>().StopRun();
        }
    }
}
