using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(PickleballRules))]
public class MatchResultUI : MonoBehaviour
{
    PickleballRules rules;
    bool show = false;
    bool playerWon = false;
    bool wasChampionDefeat = false;
    string nextTierName = "";
    string beatenTierName = "";
    int reward = 0;

    GUIStyle headerStyle, championStyle, subStyle, buttonStyle;
    bool stylesInit = false;

    void OnEnable()
    {
        rules = GetComponent<PickleballRules>();
        rules.OnMatchEnded += HandleEnded;
    }

    void OnDisable()
    {
        if (rules != null) rules.OnMatchEnded -= HandleEnded;
    }

    void HandleEnded(bool won)
    {
        playerWon = won;
        show = true;

        var dm = DifficultyManager.Instance;
        if (dm != null)
        {
            beatenTierName = dm.LastBeatenTier != null ? dm.LastBeatenTier.displayName : "";
            nextTierName = dm.CurrentTier != null ? dm.CurrentTier.displayName : "";
            reward = dm.LastReward;
            wasChampionDefeat = won
                && dm.LastBeatenTier != null
                && dm.LastBeatenTier.tier == DifficultyTier.Champion;
        }
    }

    void InitStyles()
    {
        if (stylesInit) return;

        headerStyle = new GUIStyle(GUI.skin.label)
        { fontSize = 28, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        headerStyle.normal.textColor = Color.yellow;

        championStyle = new GUIStyle(GUI.skin.label)
        { fontSize = 36, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, wordWrap = true };
        championStyle.normal.textColor = new Color(1f, 0.84f, 0f); // gold

        subStyle = new GUIStyle(GUI.skin.label)
        { fontSize = 18, alignment = TextAnchor.MiddleCenter, wordWrap = true };
        subStyle.normal.textColor = Color.white;

        buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 16 };

        stylesInit = true;
    }

    void OnGUI()
    {
        if (!show) return;
        InitStyles();

        if (wasChampionDefeat) { DrawChampionScreen(); return; }
        DrawStandardScreen();
    }

    void DrawStandardScreen()
    {
        Rect box = new Rect(Screen.width / 2 - 220, Screen.height / 2 - 140, 440, 280);
        GUI.Box(box, "");
        GUILayout.BeginArea(new Rect(box.x + 20, box.y + 20, box.width - 40, box.height - 40));

        GUILayout.Label(playerWon ? "MATCH WON!" : "MATCH LOST", headerStyle);
        GUILayout.Space(20);

        if (playerWon)
        {
            if (!string.IsNullOrEmpty(beatenTierName))
                GUILayout.Label($"You beat {beatenTierName} and earned {reward} coins.", subStyle);
            GUILayout.Label($"Next opponent: {nextTierName}", subStyle);
            GUILayout.Space(10);
            GUILayout.Label("Press [B] to open the Shop", subStyle);
            GUILayout.Space(10);

            if (GUILayout.Button("Continue (Next Match)", buttonStyle, GUILayout.Height(40)))
            {
                show = false;
                rules.RestartMatch();
            }
        }
        else
        {
            GUILayout.Label($"You drop back to: {nextTierName}", subStyle);
            GUILayout.Space(20);

            if (GUILayout.Button("Try Again", buttonStyle, GUILayout.Height(40)))
            {
                show = false;
                rules.RestartMatch();
            }
            if (GUILayout.Button("Main Menu", buttonStyle, GUILayout.Height(40)))
            {
                SceneManager.LoadScene("MainMenu");
            }
        }

        GUILayout.EndArea();
    }

    void DrawChampionScreen()
    {
        // Dim background
        Color prev = GUI.color;
        GUI.color = new Color(0f, 0f, 0f, 0.75f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = prev;

        Rect box = new Rect(Screen.width / 2 - 320, Screen.height / 2 - 200, 640, 400);
        GUI.Box(box, "");
        GUILayout.BeginArea(new Rect(box.x + 30, box.y + 30, box.width - 60, box.height - 60));

        GUILayout.Space(10);
        GUILayout.Label("CONGRATULATIONS!", championStyle);
        GUILayout.Space(8);
        GUILayout.Label("YOU ARE THE WORLD CHAMPION!", championStyle);
        GUILayout.Space(20);
        GUILayout.Label($"You earned {reward} coins.", subStyle);
        GUILayout.Label("Defend your title against the Champion difficulty.", subStyle);
        GUILayout.Space(15);
        GUILayout.Label("Press [B] to open the Shop", subStyle);
        GUILayout.Space(15);

        if (GUILayout.Button("Defend Title (Next Match)", buttonStyle, GUILayout.Height(40)))
        {
            show = false;
            rules.RestartMatch();
        }
        if (GUILayout.Button("Main Menu", buttonStyle, GUILayout.Height(40)))
        {
            SceneManager.LoadScene("MainMenu");
        }

        GUILayout.EndArea();
    }
}