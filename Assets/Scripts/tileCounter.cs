using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;

public class tileCounter : MonoBehaviour
{
    

    public Tilemap ground;
    public RuleTile Grass;

    public static int grassCount;
    [SerializeField] private int _tiles;

    public bool DebugSetNum = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AmountOfGrass();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (DebugSetNum == true)
        {
            grassCount = _tiles;
        }

        _tiles = grassCount;        
    }

    public void AmountOfGrass()
    {
        ground.CompressBounds();
        int amount = 0;
        foreach(var pos in ground.cellBounds.allPositionsWithin)
        {
            RuleTile tile = ground.GetTile<RuleTile>(pos);
            if(tile == Grass)
            {
                amount += 1;
            }
        }

        print("Amount of grass tiles: " + amount);
        grassCount = amount;
        
    }
}
