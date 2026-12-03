using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PathFinding : MonoBehaviour
{
    [Header("Pathfinding")]
    // Map size
    public int Width = 20;
    public int Height = 20;

    // Start and end 
    public Vector2Int StartCoord;
    public Vector2Int EndCoord;

    [Header("Tile")]
    public GameObject Tile;


    // Data for the "graph"
    private Node[,] MapGrid;

    //Gameobject grid for representation
    private GameObject[,] Tiles;

    // "Queue" of seen nodes
    private List<Node> Seen = new List<Node>();

    private void SetCost(int i, int j, int c)
    {
        // Set the start coord cost to zero
        MapGrid[i, j].Cost = c;
        Tiles[i, j].GetComponentInChildren<TMP_Text>().text = c.ToString();
    }

    private void Dijkstra()
    {
        //Set start node cost to zero
        //Add start node to "queue"

        //Add all other nodes to queue (with Int.MaxValue cost)
        
        //While queue is not empty:
        //- get the node with min cost
        //- go through all its neighbours:
        //  - compute current cost + distance to neighbour
        //  - if smaller than neighbour's cost: set neighbour's cost and prev coord
    }

    private void UpdateTiles()
    {

    }

    private void Awake()
    {
        // This just creates the array, but DOES NOT initialize the node-objects
        MapGrid = new Node[Width, Height];
        // Go through the whole grid
        for (int i = 0; i < Width; i++)
        {
            for (int j = 0; j < Height; j++)
            {
                MapGrid[i, j] = new Node(); // NEED TO INITIALIZE EACH ELEMENT!!!
                MapGrid[i, j].Coord.x = i;
                MapGrid[i, j].Coord.y = j;
                MapGrid[i, j].Cost = -1;    // Set the cost as "undefined"
                MapGrid[i, j].PrevCoord.x = -1; // Also set the "path from as undefined"
                MapGrid[i,j].PrevCoord.y = -1;  // for both x and y coords
            }
        }

        Tiles = new GameObject[Width, Height];
        
    }

    // Start is called before the first frame update
    void Start()
    {
        // Create the graphic representation of the grid
        for (int i = 0;i < Width;i++)
        {
            for (int j = 0; j < Height; j++)
            {
                // Store the gameobject in Tiles-grid, set this transform as the parent
                Tiles[i,j] = Instantiate(Tile, new Vector3(MapGrid[i,j].Coord.x, MapGrid[i,j].Coord.y, 0), Quaternion.identity, transform);
            }
        }

        SetCost(StartCoord.x, StartCoord.y, 0);

        // Set the start coord cost to zero
        //MapGrid[StartCoord.x, StartCoord.y].Cost = 0;
        //Tiles[StartCoord.x, StartCoord.y].GetComponentInChildren<TMP_Text>().text = "0";
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
