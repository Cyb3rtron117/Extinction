using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using static UnityEngine.ParticleSystem;

public class Flamethrower : MonoBehaviour
{
    public ParticleSystem part;
    public List<ParticleCollisionEvent> collisionEvents;
    public Vector3 pos;

    public Tilemap ground;
    public TileBase burnt;
    public TileBase grass;

    public Tilemap top;

    void Start()
    {
        part = GetComponent<ParticleSystem>();
        collisionEvents = new List<ParticleCollisionEvent>();


    }

    void OnParticleCollision(GameObject other)
    {

        // ParticleSystem part = other.GetComponent(); // *** important! Making a variable to acess the particle system of the emmiting object, in this case, the lasers from my player ship.
        int numCollisionEvents = part.GetCollisionEvents(other, collisionEvents);

        foreach (ParticleCollisionEvent collisionEvent in collisionEvents) // for each collision, do the following:
        {
            Vector3 pos = collisionEvent.intersection; // the point of intersection between the particle and the enemy
            //print(pos);

            for (int y = -1; y <= 1; y++)
            {
                for (int x = -1; x <= 1; x++)
                {
                    //print("x is " + x + "y is " + y);
                    Vector3 checkPos = new Vector3((pos.x + x), (pos.y + y), 0);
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

            if(other.tag == "tree")
            {
                Destroy(other);
            }

            if (other.tag == "raptor")
            {
                other.GetComponent<RaptorBehaviour>().TakeDamage(2f);

            }

            if (other.tag == "compy")
            {
                other.GetComponent<CompyBehaviour>().TakeDamage(2f);

            }

        }
    }
}

