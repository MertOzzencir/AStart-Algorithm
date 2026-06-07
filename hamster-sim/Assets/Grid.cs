using System;
using System.Collections.Generic;
using UnityEngine;

public class Grid : MonoBehaviour
{
    [SerializeField] private LayerMask unwalkableLayerMask;
    [SerializeField] private Vector2 gridScale;
    [SerializeField] private float gridRadius;
    [SerializeField] private TerrainType[] walkableRegions;
    private LayerMask walkableLayerMask;
    private Dictionary<int, int> walkableRegionPenaltyDictionary = new Dictionary<int, int>();
    public int MaxSize
    {
        get
        {
            return gridXSize * gridZSize;
        }
    }

    private Point[,] grids;
    private float gridDiameter;
    private int gridXSize, gridZSize;
    void Awake()
    {
        gridDiameter = gridRadius * 2;
        gridXSize = Mathf.RoundToInt(gridScale.x / gridDiameter);
        gridZSize = Mathf.RoundToInt(gridScale.y / gridDiameter);
        foreach (TerrainType region in walkableRegions)
        {
            walkableLayerMask |= region.TerrainMask.value;
            walkableRegionPenaltyDictionary.Add((int)Mathf.Log(region.TerrainMask.value, 2), region.TerrainPenalty);
        }
        CreateGrid();
    }


    private void CreateGrid()
    {
        grids = new Point[gridXSize, gridZSize];
        Vector3 gridStartPoint = transform.position - Vector3.right * gridScale.x / 2 - Vector3.forward * gridScale.y / 2;
        Debug.Log(gridStartPoint);
        for (int z = 0; z < gridZSize; z++)
        {
            for (int x = 0; x < gridXSize; x++)
            {
                Vector3 pos = gridStartPoint + Vector3.right * (x * gridDiameter + gridRadius) + Vector3.forward * (z * gridDiameter + gridRadius);
                bool walkable = !Physics.CheckSphere(pos, gridRadius, unwalkableLayerMask);
                int penalty = 0;

                if (walkable)
                {
                    Ray ray = new Ray(pos + Vector3.up * 50, Vector3.down);
                    RaycastHit hit;
                    if (Physics.Raycast(ray, out hit, 100f, walkableLayerMask))
                    {
                        walkableRegionPenaltyDictionary.TryGetValue(hit.collider.gameObject.layer, out penalty);
                    }
                }

                grids[x, z] = new Point(pos, walkable, x, z, penalty);
            }
        }
    }
    public Point GetPointFromWorldPosition(Vector3 worldPos)
    {
        float xPercent = (worldPos.x + gridScale.x / 2) / gridScale.x;
        float zPercent = (worldPos.z + gridScale.y / 2) / gridScale.y;
        xPercent = Mathf.Clamp01(xPercent);
        zPercent = Mathf.Clamp01(zPercent);
        int x = Mathf.RoundToInt(xPercent * (gridXSize - 1));
        int z = Mathf.RoundToInt(zPercent * (gridZSize - 1));
        return grids[x, z];
    }
    public List<Point> GetNeighbours(Point c)
    {
        List<Point> neighbours = new List<Point>();
        for (int z = -1; z <= 1; z++)
        {
            for (int x = -1; x <= 1; x++)
            {
                if (x == 0 && z == 0) continue;

                int xIndex = c.X_Index + x;
                int ZIndex = c.Z_Index + z;
                if (xIndex >= 0 && xIndex < gridXSize && ZIndex >= 0 && ZIndex < gridZSize)
                {
                    neighbours.Add(grids[xIndex, ZIndex]);
                }
            }
        }
        return neighbours;
    }
    void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position, new Vector3(gridScale.x, 0, gridScale.y));


        if (grids != null)
        {
            foreach (var a in grids)
            {
                if (a.Walkable)
                    Gizmos.color = Color.green;
                else
                    Gizmos.color = Color.red;
                Gizmos.DrawCube(a.Position + Vector3.up * .1f, Vector3.one * (gridDiameter - 0.01f) - Vector3.up * gridDiameter);
            }
        }
    }

    [Serializable]
    public class TerrainType
    {
        public LayerMask TerrainMask;
        public int TerrainPenalty;
    }
}
