using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameBootstrap : MonoBehaviour
{
    [SerializeField]
    private List<MonoBehaviour> gameSystems = new List<MonoBehaviour>();

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    private IEnumerator Start()
    {
        yield return InitializeSystems();

        yield return SceneManager.LoadSceneAsync("GameScene");

        yield return InitializeWorldSystems();
    }

    private IEnumerator InitializeSystems()
    {
        foreach (MonoBehaviour behaviour in gameSystems)
        {
            if (behaviour is not IGameSystem system)
            {
                Debug.LogError($"{behaviour.name} does not implement IGameSystem");
                continue;
            }

            yield return system.Initialize();
        }
    }

    private IEnumerator InitializeWorldSystems()
    {
        foreach (MonoBehaviour behaviour in gameSystems)
        {
            if (behaviour is not IGameSystem system)
            {
                Debug.LogError($"{behaviour.name} does not implement IGameSystem");
                continue;
            }

            yield return system.InitializeWorld();
        }
    }
}