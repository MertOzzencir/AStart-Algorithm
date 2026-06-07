using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NavigationController : MonoBehaviour
{
    private Grid grid;
    void Awake()
    {
        grid = GetComponent<Grid>();
    }

    public void StartFindPath(Vector3 startPos, Vector3 targetPos)
    {
        StartCoroutine(FindPath(startPos, targetPos));
    }
    private IEnumerator FindPath(Vector3 startPos, Vector3 targetPos)
    {
        Point startPoint = grid.GetPointFromWorldPosition(startPos);
        Point targetPoint = grid.GetPointFromWorldPosition(targetPos);

        if (startPoint.Walkable && targetPoint.Walkable)
        {
            Vector3[] waypoints = new Vector3[0];
            bool pathSuccess = false;
            Heap<Point> open = new Heap<Point>(grid.MaxSize);
            HashSet<Point> close = new HashSet<Point>();
            open.Add(startPoint);

            while (open.Count > 0)
            {

                Point currentPoint = open.RemoveAndGetFirstItem();
                close.Add(currentPoint);

                if (currentPoint == targetPoint)
                {
                    Debug.Log("Found Target");
                    pathSuccess = true;
                    break;
                }

                foreach (var a in grid.GetNeighbours(currentPoint))
                {
                    if (!a.Walkable || close.Contains(a))
                    {
                        continue;
                    }

                    int newGCost = currentPoint.GCost + GetDistance(currentPoint, a) + a.MovementPenalty;
                    if (newGCost < a.GCost || !open.Contains(a))
                    {
                        a.GCost = newGCost;
                        a.HCost = GetDistance(a, targetPoint);
                        a.Parent = currentPoint;
                        if (!open.Contains(a))
                            open.Add(a);
                        else
                        {
                            open.UpdateItem(a);
                        }
                    }
                }
            }
            yield return null;
            if (pathSuccess)
                waypoints = RetracePath(startPoint, targetPoint);

            PathManager.Instance.FinishedProcessingPath(waypoints, pathSuccess);
        }

    }
    private Vector3[] RetracePath(Point startPoint, Point endPoint)
    {
        List<Point> path = new List<Point>();
        Point currentPoint = endPoint;
        while (currentPoint != startPoint)
        {
            path.Add(currentPoint);
            currentPoint = currentPoint.Parent;
        }
        Vector3[] waypoints = SimplifyPath(path);
        Array.Reverse(waypoints);
        return waypoints;

    }
    Vector3[] SimplifyPath(List<Point> path)
    {
        List<Vector3> waypoints = new List<Vector3>();
        Vector2 directionOld = Vector2.zero;
        for (int i = 1; i < path.Count; i++)
        {
            Vector2 newDirection = new Vector2(path[i - 1].X_Index - path[i].X_Index, path[i - 1].Z_Index - path[i].Z_Index);
            if (newDirection != directionOld)
                waypoints.Add(path[i - 1].Position); // path[i] değil path[i-1]
            directionOld = newDirection;
        }
        waypoints.Add(path[path.Count - 1].Position); // son noktayı ekle
        return waypoints.ToArray();
    }
    private int GetDistance(Point a, Point b)
    {
        int distX = Mathf.Abs(a.X_Index - b.X_Index);
        int distZ = Mathf.Abs(a.Z_Index - b.Z_Index);
        if (distX > distZ)
            return distZ * 14 + 10 * (distX - distZ);

        return distX * 14 + 10 * (distZ - distX);
    }

}
