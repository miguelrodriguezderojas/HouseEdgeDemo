using System.Collections;
using UnityEngine;

public class InputManager : MonoBehaviour, IGameSystem
{
    public static InputManager Instance { get; private set; }

    public InputSystem_Actions Actions { get; private set; }

    public IEnumerator Initialize()
    {
        Actions = new InputSystem_Actions();
        Actions.Enable();

        yield break;
    }

    public IEnumerator InitializeWorld()
    {
        yield break;
    }

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}