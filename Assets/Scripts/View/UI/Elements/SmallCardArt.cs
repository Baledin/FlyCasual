using Ship;
using SquadBuilderNS;
using UnityEngine;
using UnityEngine.UI;
using Upgrade;

public class SmallCardArt : MonoBehaviour {

    private string ImageUrl;
    private IImageHolder ImageSource;
    private const string TEXTURENAME = "SMALLCARD_";
    private string textureCacheKey = "";

    public void Initialize(IImageHolder imageSource)
    {
        ImageSource = imageSource;
        ImageUrl = ImageSource.ImageUrl;

        this.gameObject.SetActive(false);
        textureCacheKey = TEXTURENAME + ImageUrl;
        if (ImageUrl != null) LoadTooltipImage(gameObject, ImageUrl);
    }

    private void LoadTooltipImage(GameObject thisGameObject, string url)
    {
        if (!TextureCache.Cache.ContainsKey(textureCacheKey))
        {
            Global.Instance.StartCoroutine(ImageManager.GetTexture((texture) =>
            {
                if (thisGameObject != null)
                {
                    if (texture != null)
                    {
                        SetObjectSprite(texture, ImageSource, thisGameObject, false);
                    }
                    else
                    {
                        ShowTextVersionOfCard();
                    }
                }
            }, url)); 
        }
        else
        {
            if (thisGameObject != null)
            {
                SetObjectSprite(TextureCache.Cache[textureCacheKey], ImageSource, thisGameObject, true);
            }
        }
    }

    private void SetObjectSprite(Texture2D newTexture, object imageSource, GameObject targetObject, bool textureIsScaled)
    {
        Rect crop = new Rect(0, 0, 1, 1);
        if (imageSource is GenericShip ship)
        {
            if (!textureIsScaled)
            {
                if (ship.ImageFormat == CardImageFormat.StandardLayout) TextureScale.Bilinear(newTexture, 860, 500);
                else TextureScale.Bilinear(newTexture, 503, 700);
            }
            crop = CardImageCrops.GetArt(ship);
        }
        else if (imageSource is GenericUpgrade upgrade)
        {
            if (!textureIsScaled) TextureScale.Bilinear(newTexture, 700, 503);
            crop = CardImageCrops.GetArt(upgrade);
        }
        if (!TextureCache.Cache.ContainsKey(textureCacheKey)) TextureCache.Cache.Add(textureCacheKey, newTexture);
        Sprite newSprite = CardImageCrops.CreateSprite(newTexture, crop);

        targetObject.transform.GetComponent<Image>().sprite = newSprite;
        targetObject.GetComponent<RectTransform>().sizeDelta = new Vector2(188, 188 / newSprite.rect.width * newSprite.rect.height);

        this.gameObject.SetActive(true);
    }

    private void ShowTextVersionOfCard()
    {
        try
        {
            this.gameObject.SetActive(true);
        }
        catch { }
    }
}
