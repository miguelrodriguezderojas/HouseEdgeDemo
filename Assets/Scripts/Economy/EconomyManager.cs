using System.Collections;
using UnityEngine;

public class EconomyManager : MonoBehaviour, IGameSystem
{
    public static EconomyManager Instance;

    private int playerCurrentMoney = 1000;

    [SerializeField]
    private AudioClip cashKachingClip;

    [SerializeField]
    private AudioClip payClip;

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

        AudioManager.Instance.PlayClipOneShot(cashKachingClip);
    }

    public void Pay(int amount)
    {
        playerCurrentMoney -= amount;

        AudioManager.Instance.PlayClipOneShot(payClip);
    }
}
