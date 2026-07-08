// CurrencyManager.cs
using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance { get; private set; }

    [Header("Starting Balance")]
    public int startingCoins = 200;

    int coins;
    public int Coins => coins;

    public event System.Action<int> OnCoinsChanged;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Load saved coins or use starting amount
        coins = PlayerPrefs.GetInt("PlayerCoins", startingCoins);
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        PlayerPrefs.SetInt("PlayerCoins", coins);
        OnCoinsChanged?.Invoke(coins);
        Debug.Log($"[Currency] +{amount} coins | Total: {coins}");
    }

    public bool SpendCoins(int amount)
    {
        if (coins < amount)
        {
            Debug.Log($"[Currency] Not enough coins. Have: {coins} Need: {amount}");
            return false;
        }
        coins -= amount;
        PlayerPrefs.SetInt("PlayerCoins", coins);
        OnCoinsChanged?.Invoke(coins);
        Debug.Log($"[Currency] -{amount} coins | Total: {coins}");
        return true;
    }

    public bool CanAfford(int amount) => coins >= amount;

    [ContextMenu("Add 500 Test Coins")]
    public void AddTestCoins() => AddCoins(500);
}