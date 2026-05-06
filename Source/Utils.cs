using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

public static class Utils
{
    public static string RootPath;
    public static string AssetPath;

    static Utils()
    {
        RootPath = Path.Combine(Path.GetDirectoryName(Application.dataPath) ?? string.Empty, "Mods", "SparkInTheDark.MapMod");
		AssetPath = Path.Combine(RootPath, "assets");
	}

    public static Sprite LoadSpriteFromFile(string path)
    {
        if (!File.Exists(path))
        {
            MelonLoader.MelonLogger.Error($"[Utils] File \"{path}\" is not exists !");
            return null;
        }

        byte[] fileData = File.ReadAllBytes(path);
        Texture2D texture = new(2, 2);

        if (texture.LoadImage(fileData))
        {
            return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
        }

        return null;
    }

    public static Font GetGameFont()
    {
        var defaultFont = Resources.GetBuiltinResource(typeof(Font), "LegacyRuntime.ttf") as Font;
        var obj = GameObject.Find("UserInterface/GameMenu/PauseText");
        if (obj == null)
        {
            return defaultFont;
        }
        var text = obj.GetComponent<Text>();
        if (text == null)
        {
            return defaultFont;
        }
        return text.font;
    }

    public static Color HexToColor(string hex)
    {
        if (ColorUtility.TryParseHtmlString(hex, out var color))
        {
            return color;
        }

        return new Color(1, 1, 1, 1);
    }

    public static TType GetPrivateField<TType>(this object obj, string fieldName)
    {
        FieldInfo fieldInfo = obj
            .GetType()
            .GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);

        return fieldInfo != null ? (TType)fieldInfo.GetValue(obj) : default;
    }

    public static TType GetPrivateProperty<TType>(this object obj, string propertyName)
    {
        PropertyInfo propertyInfo = obj
            .GetType()
            .GetProperty(propertyName, BindingFlags.NonPublic | BindingFlags.Instance);

        return propertyInfo != null ? (TType)propertyInfo.GetValue(obj) : default;
    }
}