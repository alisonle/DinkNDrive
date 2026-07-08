using UnityEngine;

public class DifficultyHUD : MonoBehaviour
{
    [Header("Style")]
    public int fontSize = 22;
    public Color textColor = Color.white;
    [Tooltip("Pixels from the top of the screen.")]
    public float topMargin = 12f;

    GUIStyle labelStyle;
    bool stylesInit = false;

    void InitStyles()
    {
        if (stylesInit) return;
        labelStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = fontSize,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter
        };
        labelStyle.normal.textColor = textColor;
        stylesInit = true;
    }

    void OnGUI()
    {
        var dm = DifficultyManager.Instance;
        if (dm == null || dm.CurrentTier == null) return;

        InitStyles();

        string label = $"Difficulty: {dm.CurrentTier.displayName}";

        Vector2 size = labelStyle.CalcSize(new GUIContent(label));
        float w = size.x + 40f;
        float h = size.y + 14f;

        Rect rect = new Rect((Screen.width - w) / 2f, topMargin, w, h);
        GUI.Box(rect, GUIContent.none);
        GUI.Label(rect, label, labelStyle);
    }
}