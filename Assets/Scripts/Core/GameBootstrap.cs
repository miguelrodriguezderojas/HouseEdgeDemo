using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameBootstrap : MonoBehaviour
{
    private IEnumerator Start()
    {
        yield return InitializeSystems();

        yield return SceneManager.LoadSceneAsync("GameScene");
    }

    private IEnumerator InitializeSystems()
    {
        yield return InputManager.Instance.Initialize();

        yield return TimeManager.Instance.Initialize();

        yield return SportsEventsManager.Instance.Initialize();
    }
}