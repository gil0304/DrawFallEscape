using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class CustomImageStore
{
    private const string PlayerImagePathKey = "custom_player_image_path";
    private const string EnemyImagePathsKey = "custom_enemy_image_paths";

    private const int CircularTextureSize = 512;

    [Serializable]
    private class ImagePathList
    {
        public List<string> paths = new List<string>();
    }

    public static string SaveImageToPersistentPath(string sourcePath, string prefix)
    {
        if (string.IsNullOrEmpty(sourcePath) || !File.Exists(sourcePath))
        {
            return null;
        }

        string extension = Path.GetExtension(sourcePath);

        if (string.IsNullOrEmpty(extension))
        {
            extension = ".png";
        }

        string fileName = prefix + "_" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + extension;
        string destinationPath = Path.Combine(Application.persistentDataPath, fileName);

        File.Copy(sourcePath, destinationPath, true);

        return destinationPath;
    }

    public static void SetPlayerImagePath(string imagePath)
    {
        PlayerPrefs.SetString(PlayerImagePathKey, imagePath);
        PlayerPrefs.Save();
    }

    public static string GetPlayerImagePath()
    {
        return PlayerPrefs.GetString(PlayerImagePathKey, "");
    }

    public static Sprite LoadPlayerSprite()
    {
        string path = GetPlayerImagePath();
        return LoadCircularSpriteFromPath(path);
    }

    public static void AddEnemyImagePath(string imagePath)
    {
        ImagePathList list = GetEnemyImagePathList();

        if (!list.paths.Contains(imagePath))
        {
            list.paths.Add(imagePath);
        }

        string json = JsonUtility.ToJson(list);
        PlayerPrefs.SetString(EnemyImagePathsKey, json);
        PlayerPrefs.Save();
    }

    public static List<string> GetEnemyImagePaths()
    {
        return GetEnemyImagePathList().paths;
    }

    public static List<Sprite> LoadEnemySprites()
    {
        List<Sprite> sprites = new List<Sprite>();
        List<string> paths = GetEnemyImagePaths();

        foreach (string path in paths)
        {
            Sprite sprite = LoadCircularSpriteFromPath(path);

            if (sprite != null)
            {
                sprites.Add(sprite);
            }
        }

        return sprites;
    }

    public static void ClearEnemyImages()
    {
        PlayerPrefs.DeleteKey(EnemyImagePathsKey);
        PlayerPrefs.Save();
    }

    private static ImagePathList GetEnemyImagePathList()
    {
        string json = PlayerPrefs.GetString(EnemyImagePathsKey, "");

        if (string.IsNullOrEmpty(json))
        {
            return new ImagePathList();
        }

        ImagePathList list = JsonUtility.FromJson<ImagePathList>(json);

        if (list == null || list.paths == null)
        {
            return new ImagePathList();
        }

        return list;
    }

    public static Sprite LoadCircularSpriteFromPath(string path)
    {
        if (string.IsNullOrEmpty(path) || !File.Exists(path))
        {
            return null;
        }

        byte[] imageBytes = File.ReadAllBytes(path);

        Texture2D sourceTexture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        bool loaded = sourceTexture.LoadImage(imageBytes);

        if (!loaded)
        {
            return null;
        }

        Texture2D circularTexture = CreateCircularTexture(sourceTexture, CircularTextureSize);

        Rect rect = new Rect(0, 0, circularTexture.width, circularTexture.height);
        Vector2 pivot = new Vector2(0.5f, 0.5f);

        Sprite sprite = Sprite.Create(circularTexture, rect, pivot, 100f);
        sprite.name = Path.GetFileNameWithoutExtension(path) + "_Circular";

        return sprite;
    }

    private static Texture2D CreateCircularTexture(Texture2D sourceTexture, int outputSize)
    {
        Texture2D outputTexture = new Texture2D(outputSize, outputSize, TextureFormat.RGBA32, false);

        int sourceWidth = sourceTexture.width;
        int sourceHeight = sourceTexture.height;

        float cropSize = Mathf.Min(sourceWidth, sourceHeight);
        float cropStartX = (sourceWidth - cropSize) * 0.5f;
        float cropStartY = (sourceHeight - cropSize) * 0.5f;

        float radius = 0.5f;
        float edgeSoftness = 1.5f / outputSize;

        for (int y = 0; y < outputSize; y++)
        {
            for (int x = 0; x < outputSize; x++)
            {
                float normalizedX = (x + 0.5f) / outputSize;
                float normalizedY = (y + 0.5f) / outputSize;

                float centerX = normalizedX - 0.5f;
                float centerY = normalizedY - 0.5f;
                float distanceFromCenter = Mathf.Sqrt(centerX * centerX + centerY * centerY);

                if (distanceFromCenter > radius)
                {
                    outputTexture.SetPixel(x, y, Color.clear);
                    continue;
                }

                float sourceX = cropStartX + normalizedX * cropSize;
                float sourceY = cropStartY + normalizedY * cropSize;

                float sourceU = sourceX / sourceWidth;
                float sourceV = sourceY / sourceHeight;

                Color sampledColor = sourceTexture.GetPixelBilinear(sourceU, sourceV);

                float alphaMultiplier = Mathf.Clamp01((radius - distanceFromCenter) / edgeSoftness);
                sampledColor.a *= alphaMultiplier;

                outputTexture.SetPixel(x, y, sampledColor);
            }
        }

        outputTexture.Apply();
        outputTexture.filterMode = FilterMode.Bilinear;
        outputTexture.wrapMode = TextureWrapMode.Clamp;

        return outputTexture;
    }
}