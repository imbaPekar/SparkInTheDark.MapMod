using UnityEngine.InputSystem;

[Serializable]
public class MarkerConfig
{
    public string Name;
    public Key Key;

    [Serializer.NonSerialized]
    public SpriteConfig SpriteConfig;
}