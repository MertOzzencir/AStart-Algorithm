using System;
using UnityEngine;

[Serializable]
public class Point : IHeapItem<Point>
{
    public Vector3 Position;
    public Point Parent;
    public bool Walkable;
    public int GCost, HCost;
    public int MovementPenalty;
    public int FCost { get => GCost + HCost; }
    public int HeapIndex { get => heapIndex; set => heapIndex = value; }
    public int X_Index, Z_Index;
    private int heapIndex;
    public Point(Vector3 pos, bool Walkable, int x, int z,int penalty)
    {
        Position = pos;
        this.Walkable = Walkable;
        X_Index = x;
        Z_Index = z;
        MovementPenalty = penalty;
    }

    public int CompareTo(Point other)
    {
        int compare = FCost.CompareTo(other.FCost);
        if (compare == 0)
        {
            compare = HCost.CompareTo(other.HCost);
        }
        return -compare;
    }
}
