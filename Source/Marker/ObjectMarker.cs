using UnityEngine;

public class ObjectMarker : Marker
{

    public static ObjectMarker Create(GameObject goMap, GameObject goParent, MarkerData markerData, Vector2 normalizedPosition)
    {
        ObjectMarker objectMarker = Create<ObjectMarker>(goMap, goParent, markerData, normalizedPosition);
        objectMarker.gameObject.name = $"Marker.Object.{markerData.Title}";

        return objectMarker;
    }
}