using UnityEngine;

[Serializable]
public class MarkerData
{
    public string Name;
    public Vector2 Position;

    public string SpriteName;

    [Serializer.NonSerialized]
    public Color Color;

    [Serializer.NonSerialized]
    public Sprite Sprite;

    public string Title => string.IsNullOrEmpty(Name) ? SpriteName : Name;
}