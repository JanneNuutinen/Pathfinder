using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class AStarPathFinding : MonoBehaviour
{
    [Header("Pathfinding")]
    // Map size
    public int Width = 20;
    public int Height = 20;

    // Start and end coords
    public Vector2Int StartCoord;
    public Vector2Int EndCoord;

    public bool RunAStar = false;

    [Header("Tile")]
    public GameObject Tile;

    // Data for the "graph"
    private ASNode[,] MapGrid;

    //Gameobject grid for representation
    private GameObject[,] Tiles;

    // "Queue" of seen nodes
    private List<ASNode> Queue = new List<ASNode>();
    private List<ASNode> Visited = new List<ASNode>();

    private bool IsComplete = false;

    private void UpdateTileTexts(int i, int j)
    {
        ASNode node = MapGrid[i, j];
        Coord tile = Tiles[i, j].GetComponent<Coord>();

        tile.HText.text = node.HCost.ToString();

        bool reached = node.GCost != int.MaxValue;
        tile.GText.text = reached ? node.GCost.ToString() : "00";
        tile.FText.text = reached ? (node.GCost + node.HCost).ToString() : "00";
    }

    private void SetColor(int i, int j, Color color)
    {
        Tiles[i, j].GetComponentInChildren<MeshRenderer>().material.color = color;
    }

    private int GetNeighbourDistance(ASNode a, ASNode b)
    {
        //CAREFUL! a and b HAVE to be neighbours for this to work
        if (a.Coord.x != b.Coord.x && a.Coord.y != b.Coord.y)
        {
            return 14;
        }
        else
        {
            return 10;
        }
    }

    private int GetHeuristicDistance(Vector2Int a, Vector2Int b)
    {
        float dist_x = 10f * (a.x - b.x);
        float dist_y = 10f * (a.y - b.y);

        return (int)Mathf.Sqrt(dist_x*dist_x + dist_y*dist_y);
    }

    private void ColorShortestPath()
    {
        ASNode current = MapGrid[EndCoord.x, EndCoord.y];
        while (current.PrevCoord != StartCoord)
        {
            current = MapGrid[current.PrevCoord.x, current.PrevCoord.y];
            SetColor(current.Coord.x, current.Coord.y, Color.yellow);
        }
    }

    private void StepAStar()
    {
       
        //- get the node with min cost
        int minCost = Queue.Min(x => x.FCost);
        ASNode current = Queue.First(x => x.FCost == minCost);

        //- go through all its neighbours:
        for (int i = current.Coord.x - 1; i <= current.Coord.x + 1; i++)
        {
            for (int j = current.Coord.y - 1; j <= current.Coord.y + 1; j++)
            {
                if (i < 0 || i > Width - 1 || j < 0 || j > Height - 1 || (i == current.Coord.x && j == current.Coord.y))
                {
                    continue;
                }
                else
                {
                    ASNode neighbour = MapGrid[i, j];

                    if (neighbour.Blocked)
                    {
                        continue;
                    }

                    //  - compute current cost + distance to neighbour
                    int distance = GetNeighbourDistance(current, neighbour);
                    int total_cost = current.GCost + distance;

                    //  - if smaller than neighbour's cost: set neighbour's cost and prev coord
                    if (total_cost < neighbour.GCost)
                    {
                        // --> set neighbour's cost and prev coord
                        neighbour.GCost = total_cost;
                        //neighbour.FCost = neighbour.GCost + neighbour.HCost; //Update the total (estimated) f cost
                        neighbour.PrevCoord = current.Coord;
                    }

                    neighbour.FCost = neighbour.GCost + neighbour.HCost;

                    UpdateTileTexts(neighbour.Coord.x, neighbour.Coord.y);

                    Debug.Log("GCost: " + neighbour.GCost + ", HCost: " + neighbour.HCost + " = " + neighbour.FCost);

                    if (neighbour.Coord != StartCoord && neighbour.Coord != EndCoord)
                    {
                        SetColor(neighbour.Coord.x, neighbour.Coord.y, Color.lightBlue);
                    }

                    if (!Visited.Contains(neighbour) && !Queue.Contains(neighbour))
                    {
                        Queue.Add(neighbour);   //Add the neighbour to the queue
                    }
                }
            }
        }
        //Remove current from queue
        Queue.Remove(current);
        //Add current to visited
        Visited.Add(current);
    }

    private void InitAStar()
    {
        ASNode n = MapGrid[StartCoord.x, StartCoord.y];
        n.GCost = 0;
        n.FCost = n.GCost + n.HCost;

        Queue.Add(n);
    }

    private void Awake()
    {
        // This just creates the array, but DOES NOT initialize the node-objects
        MapGrid = new ASNode[Width, Height];

        Tiles = new GameObject[Width, Height];

        // Go through the whole grid
        for (int i = 0; i < Width; i++)
        {
            for (int j = 0; j < Height; j++)
            {
                MapGrid[i, j] = new ASNode(); // NEED TO INITIALIZE EACH ELEMENT!!!
                MapGrid[i, j].Coord.x = i;
                MapGrid[i, j].Coord.y = j;
                MapGrid[i, j].GCost = int.MaxValue;    // Set the cost as
                MapGrid[i, j].HCost = GetHeuristicDistance(MapGrid[i, j].Coord, EndCoord);  //Compute the distance to end
                MapGrid[i, j].PrevCoord.x = -1; // Also set the "path from as undefined"
                MapGrid[i, j].PrevCoord.y = -1;  // for both x and y coords

                //Create the graphic representation of the grid
                //Store the gameobject in tiles-grid, set this transform as the parent
                Tiles[i, j] = Instantiate(Tile, new Vector3(MapGrid[i, j].Coord.x, MapGrid[i, j].Coord.y, 0), Quaternion.identity, transform);

                //Store the position also in the tile
                Tiles[i, j].GetComponent<Coord>().Position.x = i;
                Tiles[i, j].GetComponent<Coord>().Position.y = j;
            }
        }
        
        //Initialize start coord
        MapGrid[StartCoord.x, StartCoord.y].GCost = 0;

        for (int i = 0; i < Width; i++)
        {
            for (int j = 0; j < Height; j++)
            {
                UpdateTileTexts(i, j);
            }
        }

        SetColor(StartCoord.x, StartCoord.y, Color.green);

        //Initialize end coord
        SetColor(EndCoord.x, EndCoord.y, Color.red);
        
    }

    // Update is called once per frame
    void Update()
    {

        if (!RunAStar && !IsComplete)
        {
            if (Input.GetMouseButtonDown(0))
            {
                Vector2 mousePos = Input.mousePosition;

                if (Physics.Raycast(Camera.main.ScreenPointToRay(mousePos), out RaycastHit hit))
                {
                    Vector2Int pos = hit.transform.gameObject.GetComponent<Coord>().Position;
                    MapGrid[pos.x, pos.y].Blocked = !MapGrid[pos.x, pos.y].Blocked;
                    if (MapGrid[pos.x, pos.y].Blocked)
                    {
                        SetColor(pos.x, pos.y, Color.black);
                    }
                    else
                    {
                        if (pos != StartCoord && pos != EndCoord)
                        {
                            SetColor(pos.x, pos.y, Color.white);
                        }
                    }
                }
            }
        }

        if (RunAStar && !IsComplete)
        {
            if (Visited.Count == 0)
            {
                InitAStar();
            }

            if (!Visited.Contains(MapGrid[EndCoord.x, EndCoord.y]))
            {
                StepAStar();

                foreach (ASNode n in Visited)
                {
                    if (n.Coord != StartCoord && n.Coord != EndCoord)
                    {
                        SetColor(n.Coord.x, n.Coord.y, Color.cyan);
                    }

                }
            }
            else
            {
                IsComplete = true;
                ColorShortestPath();
            }
        }
    }
}
