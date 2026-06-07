using System;
using System.Collections;
using UnityEngine;

public class Units : MonoBehaviour
{
    [SerializeField] float speed = 50f;

    public Transform target;
    Vector3[] path;
    int targetIndex;

    void Start()
    {
        FindNewPath();
    }
    [ContextMenu("Find Path")]
    public void FindNewPath()
    {
        PathManager.RequestPath(transform.position, target.position, OnPathFound);
    }
    private void OnPathFound(Vector3[] newPath, bool success)
    {
        if (success)
        {
            path = newPath;
            targetIndex = 0;
            StopCoroutine(nameof(FollowPath));
            StartCoroutine(nameof(FollowPath));
        }

    }

    IEnumerator FollowPath()
    {
        Vector3 currentWayPoint = path[0];
        while (true)
        {
            if (transform.position == currentWayPoint)
            {
                targetIndex++;
                if (targetIndex >= path.Length)
                    yield break;
                currentWayPoint = path[targetIndex];
            }
            transform.position = Vector3.MoveTowards(transform.position, currentWayPoint, speed * Time.deltaTime);
            yield return null;
        }
    }

    public void OnDrawGizmos()
    {
        if (path != null)
        {

            for (int i = targetIndex; i < path.Length; i++)
            {
                Gizmos.color = Color.black;
                Gizmos.DrawCube(path[i], Vector3.one * .2f);
                Gizmos.color = Color.red;
                if (i == targetIndex)
                    Gizmos.DrawLine(transform.position, path[i]);
                else
                    Gizmos.DrawLine(path[i - 1], path[i]);
            }
        }
    }
}
