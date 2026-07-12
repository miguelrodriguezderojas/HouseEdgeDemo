using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class NavigationManager : MonoBehaviour, IGameSystem
{
    public static NavigationManager Instance;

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

    public Vector3 GetRandomPoint(Vector3 origin, float maxDistance)
    {
        const int maxAttempts = 10;
        NavMeshPath path = new();

        for (int i = 0; i < maxAttempts; i++)
        {
            Vector2 random = Random.insideUnitCircle * maxDistance;
            Vector3 candidate = origin + new Vector3(random.x, 0f, random.y);

            if (!NavMesh.SamplePosition(candidate, out NavMeshHit hit, 2f, NavMesh.AllAreas))
                continue;

            if (NavMesh.CalculatePath(origin, hit.position, NavMesh.AllAreas, path) &&
                path.status == NavMeshPathStatus.PathComplete)
            {
                return hit.position;
            }
        }

        return origin;
    }
}