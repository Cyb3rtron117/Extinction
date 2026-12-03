using TMPro;
using UnityEngine;

public class Scoring : MonoBehaviour
{
    [SerializeField] private int _tiles;
    [SerializeField] private int _dinos;
    public int maxDinoCount = 1;

    public static int dinoCount = 1;

    public TMP_Text TileText;
    public GameObject canvasObject;

    public int currentLevel = 1;

    public bool DebugSetNum = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        string TileText = _tiles.ToString();
        dinoCount = maxDinoCount;
    }

    // Update is called once per frame
    void Update()
    {
        if(DebugSetNum == true)
        {
            dinoCount = _dinos;
        }

        _dinos = dinoCount;

        _tiles = tileCounter.grassCount;
        TileText.SetText("Tiles left to burn: " + _tiles + "\n" + "Dinosaurs left: " + dinoCount + "/" + maxDinoCount);

        if (tileCounter.grassCount <= 1)
        {
            if(currentLevel == 1)
            {
                canvasObject.GetComponent<UImanager>().loadLevel1();
            }

            if(currentLevel == 2)
            {
                canvasObject.GetComponent<UImanager>().loadLevel2();
            }

            if(currentLevel == 3)
            {
                canvasObject.GetComponent<UImanager>().loadEnd();
            }
        }
    }
}
