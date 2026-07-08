using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DifficultyManager : MonoBehaviour
{
    public static DifficultyManager Instance { get; private set; }

    [Header("Tier Configs (drag all 6 ScriptableObjects here, in order)")]
    public List<DifficultyTierData> tiers = new List<DifficultyTierData>();

    public DifficultyTierData CurrentTier { get; private set; }
    public DifficultyTierData LastBeatenTier { get; private set; }
    public int LastReward { get; private set; }

    public event System.Action<DifficultyTierData> OnTierChanged;
    public event System.Action<DifficultyTierData> OnMatchWonEvent;
    public event System.Action<DifficultyTierData> OnMatchLostEvent;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Always start fresh at Local each game session - no persistence between runs.
        SetTier(DifficultyTier.Local, fireEvent: false);
        Debug.Log($"[Difficulty] Starting fresh at: {CurrentTier?.displayName}");
    }

    public void OnMatchWon()
    {
        var beaten = CurrentTier;
        LastBeatenTier = beaten;
        LastReward = beaten.coinReward;
        Debug.Log($"[Difficulty] Match WON at {beaten.displayName}");

        if (CurrencyManager.Instance != null && beaten.coinReward > 0)
            CurrencyManager.Instance.AddCoins(beaten.coinReward);

        DifficultyTier next = beaten.tier == DifficultyTier.Champion
            ? DifficultyTier.Champion // stay defending
            : (DifficultyTier)((int)beaten.tier + 1);

        SetTier(next);
        OnMatchWonEvent?.Invoke(beaten);
    }

    public void OnMatchLost()
    {
        Debug.Log($"[Difficulty] Match LOST at {CurrentTier.displayName} - resetting to Local");
        var lostAt = CurrentTier;
        LastBeatenTier = null;
        LastReward = 0;
        SetTier(DifficultyTier.Local);
        OnMatchLostEvent?.Invoke(lostAt);
    }

    public void SetTier(DifficultyTier tier, bool fireEvent = true)
    {
        var data = tiers.FirstOrDefault(t => t != null && t.tier == tier);
        if (data == null)
        {
            Debug.LogError($"[Difficulty] Missing tier asset for {tier}!");
            return;
        }

        CurrentTier = data;
        if (fireEvent) OnTierChanged?.Invoke(data);
    }

    [ContextMenu("DEBUG / Reset to Local")]
    public void DebugResetToLocal() => SetTier(DifficultyTier.Local);
}