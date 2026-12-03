using UnityEngine;

public class Corpse : MonoBehaviour
{
    public bool Looted = false;
    public GameObject icon;
    public AudioSource boopSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player" && Looted == false)
        {
            print("interact");
            Looted = true;
            collision.gameObject.GetComponent<PlayerManager>().Resupply();
            Destroy(icon);
            boopSound.Play();
        }
    }
}
