using MelonLoader;
using UnityEngine;
using UnityEngine.EventSystems;

public class UserMarker : Marker, IPointerClickHandler
{
    private MarkerData _markerData;

    public event Action<MarkerData> RemoveMarkerEvent;

    public static UserMarker Create(GameObject goMap, GameObject goParent, MarkerData markerData, Vector2 normalizedPosition)
    {
        UserMarker userMarker = Create<UserMarker>(goMap, goParent, markerData, normalizedPosition);
        userMarker.gameObject.name = $"Marker.User.{markerData.Title}";
        userMarker._markerData = markerData;

        return userMarker;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            RemoveMarkerEvent?.Invoke(_markerData);
        }
    }
}