using UnityEngine;

/// <summary>
/// Common look of the windows of replays
/// </summary>
public static class ReplayWindow
{
    // Standard window is 72% opaque, it is 82% with this layer under it
    private static readonly Color BackgroundColor = new Color(0, 0, 0, 0.36f);

    // Title of a dragged window is always reachable
    private const int MIN_VISIBLE_SIZE = 100;

    public static Rect Draw(int id, Rect rect, GUI.WindowFunction function, string title)
    {
        // Windows are always drawn over the other controls, so this layer is under the window. One pixel is left for its round corners.
        Rect background = new Rect(rect.x + 1, rect.y + 1, rect.width - 2, rect.height - 2);
        if (rect.height > 2) GUI.DrawTexture(background, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, BackgroundColor, 0, 0);

        return KeepOnScreen(GUILayout.Window(id, rect, function, title));
    }

    private static Rect KeepOnScreen(Rect rect)
    {
        Vector2 screen = new Vector2(Screen.width, Screen.height) / GUI.matrix.lossyScale.x;
        rect.x = Mathf.Clamp(rect.x, MIN_VISIBLE_SIZE - rect.width, screen.x - MIN_VISIBLE_SIZE);
        rect.y = Mathf.Clamp(rect.y, 0, screen.y - MIN_VISIBLE_SIZE);
        return rect;
    }
}
