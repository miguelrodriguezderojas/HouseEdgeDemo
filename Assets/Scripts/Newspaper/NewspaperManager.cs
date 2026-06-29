using System.Collections;
using UnityEngine;

public class NewspaperManager : MonoBehaviour, IGameSystem
{
    public static NewspaperManager Instance;

    [SerializeField] private Newspaper newspaperPrefab;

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

    public void SpawnNewspaper(Transform spawn)
    {
        Newspaper newspaper = Instantiate(newspaperPrefab, spawn.position, spawn.rotation);

        newspaper.Initialize(TimeManager.Instance.GetCurrentDay(), SportsEventsManager.Instance.GetUpcomingEvents());
    }
}
