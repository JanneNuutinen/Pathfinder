using UnityEngine;

public class ASNode
{
    public Vector2Int Coord;
    public int GCost;
    public int FCost;
    public int HCost;
    public Vector2Int PrevCoord;
    public bool Blocked;

    public ASNode()
    {
        Coord = new Vector2Int(-1, -1);
        FCost = -1;
        GCost = int.MaxValue;
        HCost = 0;
        PrevCoord = new Vector2Int(-1, -1);
        Blocked = false;
    }

}
