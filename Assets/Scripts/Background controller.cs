using UnityEngine;

public class Backgroundcontroller : MonoBehaviour
{
    private float startposX, length, startposY;
    public GameObject cam;
    public float parallaxEffect;
    public float parallaxEffectY;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startposX = transform.position.x;
        startposY = transform.position.y;
        length = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float horizontalDistance = cam.transform.position.x * parallaxEffect;
        float verticalDistance = cam.transform.position.y * parallaxEffectY;
        float movement = cam.transform.position.x * (1-parallaxEffect);

        transform.position = new Vector3(startposX + horizontalDistance, startposY + verticalDistance, transform.position.z);

        if(movement > startposX + length)
        {
            startposX += length;
        }

        else if (movement < startposX - length)
        {
            startposX -= length;
        }
    }
}
