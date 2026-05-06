using UnityEngine;

[Serializable]
public class WorldConfig : SpriteConfig
{
    public Rect Bounds;
    public float RotationOffset;

    public Vector2 WorldPositionToMap(Vector2 position)
    {
        Rect worldBounds = Bounds;
        float normalizedX = Mathf.InverseLerp(worldBounds.min.x, worldBounds.max.x, position.x);
        float normalizedY = Mathf.InverseLerp(worldBounds.min.y, worldBounds.max.y, position.y);

        normalizedX = Mathf.Clamp01(normalizedX);
        normalizedY = Mathf.Clamp01(normalizedY);

        return new Vector2(normalizedX, normalizedY);
    }

    public Vector2 MapToWorldPosition(Vector2 normalizedPosition)
    {
        Rect worldBounds = Bounds;
        float positionX = Mathf.Lerp(worldBounds.min.x, worldBounds.max.x, normalizedPosition.x);
        float positionY = Mathf.Lerp(worldBounds.min.y, worldBounds.max.y, normalizedPosition.y);

        return new Vector3(positionX, positionY);
    }
}