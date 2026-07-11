using System.Collections;
using UnityEngine;

public class EconomyManager : MonoBehaviour, IGameSystem
{
    public static EconomyManager Instance;

    private int playerCurrentMoney = 1000;

    public IEnumerator Initialize()
    {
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

    public int GetCurrentPlayerMoney()
    {
        return playerCurrentMoney;
    }

    public bool CanAfford(int amount)
    {
        return playerCurrentMoney >= amount;
    }

    public void Receive(int amount)
    {
        playerCurrentMoney += amount;
    }

    public void Pay(int amount)
    {
        playerCurrentMoney -= amount;
    }
}
