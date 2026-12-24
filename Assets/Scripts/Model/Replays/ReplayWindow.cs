using UnityEngine;

/// <summary>
/// Common look of the windows of replays
/// </summary>
public static class ReplayWindow
{
    // Standard window is 72% opaque, it is 82% with this layer under it
    private static readonly Color BackgroundColor = new Color(0, 0, 0, 0.36f);

    public static Rect Draw(int id, Rect rect, GUI.WindowFunction function, string title)
    {
        // Windows are always drawn over the other controls, so this layer is under the window. One pixel is left for its round corners.
        Rect background = new Rect(rect.x + 1, rect.y + 1, rect.width - 2, rect.height - 2);
        if (rect.height > 2) GUI.DrawTexture(background, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, BackgroundColor, 0, 0);

        return GUILayout.Window(id, rect, function, title);
    }
}
