// ShopUI.cs
using UnityEngine;

public class ShopUI : MonoBehaviour
{
    bool showShop = false;
    Vector2 scrollPos;
    GUIStyle headerStyle;
    GUIStyle buttonStyle;
    GUIStyle ownedStyle;
    GUIStyle cantAffordStyle;
    bool stylesInit = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
            showShop = !showShop;
    }

    void InitStyles()
    {
        if (stylesInit) return;
        headerStyle = new GUIStyle(GUI.skin.label);
        headerStyle.fontSize = 18;
        headerStyle.fontStyle = FontStyle.Bold;
        headerStyle.normal.textColor = Color.yellow;
        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 13;
        buttonStyle.normal.textColor = Color.white;
        ownedStyle = new GUIStyle(GUI.skin.button);
        ownedStyle.fontSize = 13;
        ownedStyle.normal.textColor = Color.green;
        cantAffordStyle = new GUIStyle(GUI.skin.button);
        cantAffordStyle.fontSize = 13;
        cantAffordStyle.normal.textColor = Color.grey;
        stylesInit = true;
    }

    void OnGUI()
    {
        if (!showShop) return;
        InitStyles();

        GUI.Box(new Rect(Screen.width / 2 - 200, 50, 400, 500), "");
        GUILayout.BeginArea(new Rect(Screen.width / 2 - 190, 60, 380, 480));

        GUILayout.Label("PADDLE SHOP", headerStyle);
        GUILayout.Label($"Coins: {CurrencyManager.Instance?.Coins ?? 0}");
        GUILayout.Space(10);

        if (GUILayout.Button("+ Add 500 Test Coins", buttonStyle))
            CurrencyManager.Instance?.AddCoins(500);

        GUILayout.Space(10);
        GUILayout.Label("── Available Paddles ──");
        GUILayout.Space(5);

        var items = ShopManager.Instance?.GetShopItems();
        if (items == null || items.Count == 0)
        {
            GUILayout.Label("No paddles in shop.\nUncheck 'Unlocked By Default' on paddles to add them.");
            GUILayout.EndArea();
            return;
        }

        scrollPos = GUILayout.BeginScrollView(scrollPos, GUILayout.Height(340));
        foreach (var item in items)
        {
            GUILayout.BeginVertical(GUI.skin.box);
            GUILayout.Label($"{item.paddle.paddleName}  —  {item.paddle.price} coins");
            GUILayout.Label($"Pow:{item.paddle.power}  Dbl:{item.paddle.doubler}  " +
                            $"Crv:{item.paddle.curve}  Spn:{item.paddle.spin}  " +
                            $"Acc:{item.paddle.accuracy}");
            if (item.owned)
                GUILayout.Button("✓ Owned", ownedStyle);
            else if (!item.canAfford)
                GUILayout.Button($"Need {item.paddle.price} coins", cantAffordStyle);
            else if (GUILayout.Button($"Buy — {item.paddle.price} coins", buttonStyle))
                ShopManager.Instance.TryPurchase(item.paddle);
            GUILayout.EndVertical();
            GUILayout.Space(4);
        }
        GUILayout.EndScrollView();

        if (GUILayout.Button("Close [B]", buttonStyle))
            showShop = false;

        GUILayout.EndArea();
    }
}