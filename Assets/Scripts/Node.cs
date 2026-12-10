using UnityEngine;

public class Node
{
    public Vector2Int Coord;
    public int Cost;
    public int HeuristicCost;
    public Vector2Int PrevCoord;
    public bool Blocked;

    public Node()
    {
        Coord = new Vector2Int(-1, -1);
        Cost = -1;
        HeuristicCost = 0;
        PrevCoord = new Vector2Int(-1, -1);
        Blocked = false;
    }

    public int TotalCost()
    {
        return Cost + HeuristicCost;
    }

}
