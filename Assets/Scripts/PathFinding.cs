using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class PathFinding : MonoBehaviour
{
    [Header("Pathfinding")]
    // Map size
    public int Width = 20;
    public int Height = 20;

    // Start and end coords
    public Vector2Int StartCoord;
    public Vector2Int EndCoord;

    public bool RunDijkstra = false;

    [Header("Tile")]
    public GameObject Tile;

    // Data for the "graph"
    private Node[,] MapGrid;

    //Gameobject grid for representation
    private GameObject[,] Tiles;

    // "Queue" of seen nodes
    private List<Node> Queue = new List<Node>();
    private List<Node> Visited = new List<Node>();

    private bool IsComplete = false;

    private void SetCost(int i, int j, int c)
    {
        // Set the start coord cost to zero
        MapGrid[i, j].Cost = c;
        Tiles[i, j].GetComponentInChildren<TMP_Text>().text = c.ToString();
    }

    private void SetColor(int i, int j, Color color)
    {
        Tiles[i, j].GetComponentInChildren<MeshRenderer>().material.color = color;
    }

    private int GetNeighbourDistance(Node a, Node b)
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

    private void ColorShortestPath()
    {
        Node current = MapGrid[EndCoord.x, EndCoord.y];
        while (current.PrevCoord != StartCoord)
        {
            current = MapGrid[current.PrevCoord.x, current.PrevCoord.y];
            SetColor(current.Coord.x, current.Coord.y, Color.yellow);
        }
    }

    private void InitDijkstra()
    {
        //Add all other nodes to queue (with Int.MaxValue cost)
        foreach (Node n in MapGrid)
        {
            if (!n.Blocked)
            {
                Queue.Add(n);
            }
        }
    }

    private void StepDijkstra()
    {
            //- get the node with min cost
            int minCost = Queue.Min(x => x.Cost);
            Node current = Queue.First(x => x.Cost == minCost);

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
                        Node neighbour = MapGrid[i, j];

                        if (neighbour.Blocked)
                        {
                            continue;
                        }

                        //  - compute current cost + distance to neighbour
                        int distance = GetNeighbourDistance(current, neighbour);
                        int total_cost = current.Cost + distance;
                        Debug.Log("Dist: " + distance + ", Total cost" + total_cost);

                        //  - if smaller than neighbour's cost: set neighbour's cost and prev coord
                        if (total_cost < neighbour.Cost)
                        {
                            // --> set neighbour's cost and prev coord
                            SetCost(i, j, total_cost);
                            neighbour.PrevCoord = current.Coord;
                        }
                    }
                }
            }
            //Remove current from queue
            Queue.Remove(current);
            //Add current to visited
            Visited.Add(current);
    }



    private void Dijkstra()
    {
        //Set start node cost to zero -- Done in Start()
        //Add start node to "queue" -- We need a list (or PriorityQueue?)

        //Add all other nodes to queue (with Int.MaxValue cost)
        foreach (Node n in MapGrid)
        {
            if (!n.Blocked)
            {
                Queue.Add(n);
            }
        }
        
        //While queue is not empty:
        while (Queue.Count > 0)
        {
            //- get the node with min cost
            int minCost = Queue.Min(x => x.Cost);
            Node current = Queue.First(x => x.Cost == minCost);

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
                        Node neighbour = MapGrid[i, j];

                        if (neighbour.Blocked)
                        {
                            continue;
                        }

                        //  - compute current cost + distance to neighbour
                        int distance = GetNeighbourDistance(current, neighbour);
                        int total_cost = current.Cost + distance;
                        Debug.Log("Dist: " + distance + ", Total cost" + total_cost);

                        //  - if smaller than neighbour's cost: set neighbour's cost and prev coord
                        if (total_cost < neighbour.Cost)
                        {
                            // --> set neighbour's cost and prev coord
                            SetCost(i, j, total_cost);
                            neighbour.PrevCoord = current.Coord;
                        }
                    }
                }
            }
            //Remove current from queue
            Queue.Remove(current);
        }
        IsComplete = true;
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
                MapGrid[i, j].Cost = int.MaxValue;    // Set the cost as "undefined"
                MapGrid[i, j].PrevCoord.x = -1; // Also set the "path from as undefined"
                MapGrid[i, j].PrevCoord.y = -1;  // for both x and y coords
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

                Tiles[i, j].GetComponent<Coord>().Position.x = i;
                Tiles[i, j].GetComponent<Coord>().Position.y = j;
            }
        }

        // Set the start coord cost to zero
        SetCost(StartCoord.x, StartCoord.y, 0);

        //Set the start tile color to green
        SetColor(StartCoord.x, StartCoord.y, Color.green);

        //Set the end tile color to green
        SetColor(EndCoord.x, EndCoord.y, Color.red);

        
    }

    // Update is called once per frame
    void Update()
    {
        
        if (!RunDijkstra && !IsComplete)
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

        if (RunDijkstra && !IsComplete)
        {
            if (Visited.Count == 0)
            {
                InitDijkstra();
            }

            if (Queue.Count > 0)
            {
                StepDijkstra();

                foreach (Node n in Visited)
                {
                    if (n.Coord != StartCoord && n.Coord != EndCoord)
                    {
                        SetColor(n.Coord.x, n.Coord.y, Color.magenta);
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
