// ShopManager.cs
using UnityEngine;
using System.Collections.Generic;

public class ShopManager : MonoBehaviour
{
    public static ShopManager Instance { get; private set; }

    public event System.Action OnShopUpdated;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public List<ShopItemState> GetShopItems()
    {
        var items = new List<ShopItemState>();
        foreach (var paddle in PaddleDatabase.Instance.allPaddles)
        {
            // Skip paddles that are free/unlocked by default
            if (paddle.unlockedByDefault) continue;

            items.Add(new ShopItemState
            {
                paddle = paddle,
                owned = PaddleDatabase.Instance.IsPaddleUnlocked(paddle),
                canAfford = CurrencyManager.Instance.CanAfford(paddle.price)
            });
        }
        return items;
    }

    public bool TryPurchase(PaddleData paddle)
    {
        bool success = PaddleDatabase.Instance.PurchasePaddle(paddle);
        if (success) OnShopUpdated?.Invoke();
        return success;
    }
}

// Simple data container for shop UI
public class ShopItemState
{
    public PaddleData paddle;
    public bool owned;
    public bool canAfford;
}