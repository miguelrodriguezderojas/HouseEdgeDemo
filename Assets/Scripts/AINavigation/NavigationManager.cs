using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class NavigationManager : MonoBehaviour, IGameSystem
{
    public static NavigationManager Instance;

    private static readonly List<NavMeshPoint> points = new();

    public static IReadOnlyList<NavMeshPoint> Points => points;

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public IEnumerator Initialize()
    {
        yield break;
    }

    public IEnumerator InitializeWorld()
    {
        yield break;
    }

    public void Register(NavMeshPoint point)
    {
        points.Add(point);
    }

    public void Unregister(NavMeshPoint point)
    {
        points.Remove(point);
    }

    public Vector3 GetRandomPoint(Vector3 origin, float maxDistance)
    {
        var candidates = points
        .Where(point =>
            Vector3.Distance(origin, point.transform.position) <= maxDistance)
        .ToArray();

        if (candidates.Length == 0)
            return origin;

        NavMeshPoint point = candidates[Random.Range(0, candidates.Length)];

        return GetRandomPositionInPoint(point);
    }

    private Vector3 GetRandomPositionInPoint(NavMeshPoint point)
    {
        for (int i = 0; i < 10; i++)
        {
            Vector2 offset = Random.insideUnitCircle * point.GetRadius();

            Vector3 candidate =
                point.transform.position +
                new Vector3(offset.x, 0f, offset.y);

            if (NavMesh.SamplePosition(candidate,
                out NavMeshHit hit,
                2f,
                NavMesh.AllAreas))
            {
                return hit.position;
            }
        }

        return point.transform.position;
    }
}