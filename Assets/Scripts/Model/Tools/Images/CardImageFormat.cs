using Ship;
using System.Collections.Generic;
using UnityEngine;
using Upgrade;

/// <summary>
/// Layout of a card image. It is set by hand on the card (ImageFormat = CardImageFormat.XWA), next to its
/// NameCanonical or ImageUrl, and it is never guessed from the image itself.
/// Subclasses inherit the value: set it again only if the subclass uses an image with another layout.
/// </summary>
public enum CardImageFormat
{
    Original,       // FFG / AMG layout, also used by older XWA cards
    StandardLayout, // Landscape pilot card, default for pilots with IsStandardLayout
    XWA             // Wide art at the top, text box shifted to a side below it
}

/// <summary>
/// Formats of pilot images by path. Tooltips receive only a path (from actions, tokens, decisions etc.),
/// and that path is always read from ImageUrl of a card, so the card reports its format at that moment.
/// </summary>
public static class CardImageFormats
{
    private static readonly Dictionary<string, CardImageFormat> Formats = new();

    public static void Remember(string imagePath, CardImageFormat format)
    {
        if (!string.IsNullOrEmpty(imagePath)) Formats[imagePath] = format;
    }

    public static CardImageFormat Get(string imagePath)
    {
        return Formats.TryGetValue(imagePath, out CardImageFormat format) ? format : CardImageFormat.Original;
    }
}

/// <summary>
/// Crop areas for every card layout. All values are fractions of the image size (0..1), measured from
/// the top left corner, so they do not depend on the resolution of the image.
/// </summary>
public static class CardImageCrops
{
    // Art shown next to descriptions of abilities and decisions
    private static readonly Rect PilotArt = new(0f, 0f, 1f, 0.293f);
    private static readonly Rect PilotArtStandardLayout = new(0.15f, 0.15f, 0.47f, 0.33f);
    private static readonly Rect PilotArtXwa = new(0.22f, 0.17f, 0.70f, 0.26f);
    private static readonly Rect UpgradeArt = new(0.401f, 0f, 0.563f, 0.402f);
    private static readonly Rect UpgradeArtXwa = new(0.125f, 0.015f, 0.67f, 0.48f);

    // Compact upgrade panels: the original layout fits in one area, the XWA layout needs art and text separately
    private static readonly Rect UpgradeCompact = new(0.402f, 0.007f, 0.567f, 0.986f);
    private static readonly Rect UpgradeCompactArtXwa = new(0.25f, 0.005f, 0.46f, 0.53f);
    private static readonly Rect UpgradeCompactTextXwa = new(0.23f, 0.57f, 0.77f, 0.43f);

    // Configuration cards are mirrored, but their original layout is not perfectly symmetrical
    private const float ConfigurationArtX = 0.036f;
    private const float ConfigurationCompactX = 0.031f;

    private const int CompactTextureScale = 2;

    public static Rect GetArt(GenericShip ship)
    {
        return ship.ImageFormat switch
        {
            CardImageFormat.StandardLayout => PilotArtStandardLayout,
            CardImageFormat.XWA => PilotArtXwa,
            _ => PilotArt
        };
    }

    public static Rect GetArt(GenericUpgrade upgrade)
    {
        bool isConfiguration = upgrade.HasType(UpgradeType.Configuration);

        if (upgrade.ImageFormat == CardImageFormat.XWA) return isConfiguration ? Mirror(UpgradeArtXwa) : UpgradeArtXwa;

        return isConfiguration ? WithX(UpgradeArt, ConfigurationArtX) : UpgradeArt;
    }

    public static Rect GetCompact(GenericUpgrade upgrade)
    {
        return upgrade.HasType(UpgradeType.Configuration) ? WithX(UpgradeCompact, ConfigurationCompactX) : UpgradeCompact;
    }

    public static Sprite CreateSprite(Texture2D texture, Rect crop)
    {
        // Texture coordinates start at the bottom left corner
        Rect pixels = Rect.MinMaxRect(
            Mathf.Round(crop.xMin * texture.width),
            Mathf.Round((1f - crop.yMax) * texture.height),
            Mathf.Min(Mathf.Round(crop.xMax * texture.width), texture.width),
            Mathf.Round((1f - crop.yMin) * texture.height)
        );

        return Sprite.Create(texture, pixels, Vector2.zero);
    }

    /// <summary>
    /// XWA upgrades are too wide for a compact panel, so its image is assembled from two areas of the card:
    /// center of the art, and the whole text box below it
    /// </summary>
    public static Texture2D CreateCompactXwa(Texture2D source, GenericUpgrade upgrade, Vector2 panelSize)
    {
        bool isConfiguration = upgrade.HasType(UpgradeType.Configuration);
        Rect art = isConfiguration ? Mirror(UpgradeCompactArtXwa) : UpgradeCompactArtXwa;
        Rect text = isConfiguration ? Mirror(UpgradeCompactTextXwa) : UpgradeCompactTextXwa;

        int width = (int)panelSize.x * CompactTextureScale;
        int height = (int)panelSize.y * CompactTextureScale;

        // Text box keeps its proportions, the art takes the remaining height
        float textAspect = (text.width * source.width) / (text.height * source.height);
        int textHeight = Mathf.Clamp(Mathf.RoundToInt(width / textAspect), 1, height - 1);

        source.wrapMode = TextureWrapMode.Clamp;
        Texture2D result = new(width, height, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        CopyArea(source, text, result, 0, textHeight);
        CopyArea(source, art, result, textHeight, height - textHeight);
        result.Apply();

        return result;
    }

    private static void CopyArea(Texture2D source, Rect crop, Texture2D target, int targetY, int targetHeight)
    {
        RenderTexture renderTexture = RenderTexture.GetTemporary(target.width, targetHeight, 0, RenderTextureFormat.ARGB32);
        RenderTexture previous = RenderTexture.active;

        try
        {
            Graphics.Blit(source, renderTexture, crop.size, new Vector2(crop.xMin, 1f - crop.yMax));
            RenderTexture.active = renderTexture;
            target.ReadPixels(new Rect(0, 0, target.width, targetHeight), 0, targetY);
        }
        finally
        {
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(renderTexture);
        }
    }

    private static Rect Mirror(Rect crop) => WithX(crop, 1f - crop.xMax);

    private static Rect WithX(Rect crop, float x) => new(x, crop.y, crop.width, crop.height);
}
