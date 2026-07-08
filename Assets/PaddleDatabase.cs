// PaddleDatabase.cs
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class PaddleDatabase : MonoBehaviour
{
    public static PaddleDatabase Instance { get; private set; }

    [Header("All Paddles in Game")]
    public List<PaddleData> allPaddles;

    private HashSet<string> unlockedPaddleNames = new HashSet<string>();
    private PaddleData activePaddle;

    public PaddleData ActivePaddle => activePaddle;

    public event System.Action<PaddleData> OnPaddleUnlocked;
    public event System.Action<PaddleData> OnActivePaddleChanged;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        InitializeUnlocks();
        Debug.Log($"[PaddleDB] Started. Active: '{activePaddle?.paddleName}'");
    }

    void InitializeUnlocks()
    {
        unlockedPaddleNames.Clear();
        foreach (var paddle in allPaddles)
            if (paddle.unlockedByDefault)
                unlockedPaddleNames.Add(paddle.paddleName);

        activePaddle = allPaddles.FirstOrDefault(p => p.unlockedByDefault);
    }


    public bool IsPaddleUnlocked(PaddleData paddle) =>
        unlockedPaddleNames.Contains(paddle.paddleName);

    public void UnlockPaddle(string paddleName)
    {
        var paddle = allPaddles.Find(p => p.paddleName == paddleName);
        if (paddle == null) { Debug.LogWarning($"Paddle '{paddleName}' not found."); return; }
        if (unlockedPaddleNames.Add(paddleName))
        {
            Debug.Log($"[PaddleDB] Unlocked: {paddleName}");
            OnPaddleUnlocked?.Invoke(paddle);
        }
    }

    public void SetActivePaddle(PaddleData paddle)
    {
        if (!IsPaddleUnlocked(paddle))
        {
            Debug.LogWarning($"[PaddleDB] '{paddle.paddleName}' is locked!");
            return;
        }
        activePaddle = paddle;
        OnActivePaddleChanged?.Invoke(paddle);
        Debug.Log($"[PaddleDB] Active: {paddle.paddleName}");
    }

    public List<PaddleData> GetUnlockedPaddles() =>
        allPaddles.Where(p => IsPaddleUnlocked(p)).ToList();

    public bool PurchasePaddle(PaddleData paddle)
    {
        if (IsPaddleUnlocked(paddle))
        {
            Debug.Log($"[Shop] Already own '{paddle.paddleName}'");
            return false;
        }

        if (CurrencyManager.Instance == null)
        {
            Debug.LogWarning("[Shop] CurrencyManager not found!");
            return false;
        }

        if (!CurrencyManager.Instance.SpendCoins(paddle.price))
        {
            Debug.Log($"[Shop] Can't afford '{paddle.paddleName}' (costs {paddle.price})");
            return false;
        }

        UnlockPaddle(paddle.paddleName);
        Debug.Log($"[Shop] Purchased '{paddle.paddleName}'!");
        return true;
    }
}