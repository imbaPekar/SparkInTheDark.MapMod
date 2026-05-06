using UnityEngine;

[Serializable]
public class SpriteConfig
{
    public string Name;
    public string File;

    [Serializer.NonSerialized]
    public Sprite Sprite;

    public void Load()
    {
        if (Sprite != null)
            return;

        string path = Path.Combine(Utils.AssetPath, File);
        Sprite = Utils.LoadSpriteFromFile(path);
    }
}