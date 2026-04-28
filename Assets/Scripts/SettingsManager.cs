using TMPro;
using UnityEngine;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class SettingsManager : MonoBehaviour
{
    [Header("Preview UI")]
    public Image playerPreviewImage;
    public Image latestEnemyPreviewImage;
    public TextMeshProUGUI enemyCountText;

    void OnEnable()
    {
        RefreshPreview();
    }

    public void ChoosePlayerImage()
    {
        PickImage("player", true);
    }

    public void AddEnemyImage()
    {
        PickImage("enemy", false);
    }

    public void ClearEnemyImages()
    {
        CustomImageStore.ClearEnemyImages();
        RefreshPreview();
    }

    void PickImage(string prefix, bool isPlayer)
    {
#if UNITY_EDITOR
        string path = EditorUtility.OpenFilePanel("Select Image", "", "png,jpg,jpeg");

        if (string.IsNullOrEmpty(path))
        {
            return;
        }

        SavePickedImage(path, prefix, isPlayer);
#else
        NativeGallery.GetImageFromGallery((path) =>
        {
            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            SavePickedImage(path, prefix, isPlayer);

        }, "Select Image", "image/*");
#endif
    }

    void SavePickedImage(string sourcePath, string prefix, bool isPlayer)
    {
        string savedPath = CustomImageStore.SaveImageToPersistentPath(sourcePath, prefix);

        if (string.IsNullOrEmpty(savedPath))
        {
            return;
        }

        if (isPlayer)
        {
            CustomImageStore.SetPlayerImagePath(savedPath);
        }
        else
        {
            CustomImageStore.AddEnemyImagePath(savedPath);
        }

        RefreshPreview();
    }

    void RefreshPreview()
    {
        RefreshPlayerPreview();
        RefreshEnemyPreview();
    }

    void RefreshPlayerPreview()
    {
        if (playerPreviewImage == null)
        {
            return;
        }

        Sprite playerSprite = CustomImageStore.LoadPlayerSprite();

        if (playerSprite != null)
        {
            playerPreviewImage.sprite = playerSprite;
            playerPreviewImage.color = Color.white;
            playerPreviewImage.preserveAspect = true;
        }
    }

    void RefreshEnemyPreview()
    {
        int enemyImageCount = CustomImageStore.GetEnemyImagePaths().Count;

        if (enemyCountText != null)
        {
            enemyCountText.text = "Enemy Images: " + enemyImageCount;
        }

        if (latestEnemyPreviewImage == null)
        {
            return;
        }

        var enemySprites = CustomImageStore.LoadEnemySprites();

        if (enemySprites.Count > 0)
        {
            latestEnemyPreviewImage.sprite = enemySprites[enemySprites.Count - 1];
            latestEnemyPreviewImage.color = Color.white;
            latestEnemyPreviewImage.preserveAspect = true;
        }
    }
}