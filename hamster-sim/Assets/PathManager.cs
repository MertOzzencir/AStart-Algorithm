using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathManager : MonoBehaviour
{
    public static PathManager Instance;
    private Queue<PathRequest> pathRequestQueue = new Queue<PathRequest>();
    private PathRequest currentRequest;
    private NavigationController pathFinding;
    bool isProccesingPath;

    void Awake()
    {
        Instance = this;
        pathFinding = GetComponent<NavigationController>();
    }
    public static void RequestPath(Vector3 startPos, Vector3 targetPos, Action<Vector3[], bool> callback)
    {
        PathRequest newRequest = new PathRequest(startPos, targetPos, callback);
        Instance.pathRequestQueue.Enqueue(newRequest);
        Instance.TryProcessNext();
    }
    private void TryProcessNext()
    {
        if (!isProccesingPath && pathRequestQueue.Count > 0)
        {
            currentRequest = pathRequestQueue.Dequeue();
            isProccesingPath = true;
            pathFinding.StartFindPath(currentRequest.StartPos,currentRequest.TargetPos);
        }
    }
    public void FinishedProcessingPath(Vector3[] path, bool success)
    {
        currentRequest.Callback?.Invoke(path,success);
        isProccesingPath= false;
        TryProcessNext();
    }
   

    private struct PathRequest
    {
        public Vector3 StartPos;
        public Vector3 TargetPos;
        public Action<Vector3[], bool> Callback;
        public PathRequest(Vector3 startPos, Vector3 targetPos, Action<Vector3[], bool> callback)
        {
            StartPos = startPos;
            TargetPos = targetPos;
            Callback = callback;
        }
    }
}

