using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

class BaseMap : MonoBehaviour
{
    protected GameObject _map;
    protected GameObject _mapImage;

    protected Dictionary<MarkerData, Marker> _markers = [];
    protected PlayerMarker _markerPlayer;

    public event Action<MarkerData> RemoveMarkerEvent;

    public virtual bool Active
    {
        get => gameObject.activeSelf;
        set => gameObject.SetActive(value);
    }

    public void UpdateWorld()
    {
        Image image = _mapImage.GetComponent<Image>();
        if (image == null)
            return;

        image.sprite = Manager.Instance?.Context?.CurrentWorld?.Sprite;
    }

    private Marker CreateMarker(MarkerData markerData, Vector2 normalizedPosition)
    {
        return markerData switch
        {
            ObjectMarkerData _ => ObjectMarker.Create(_map, _mapImage.gameObject, markerData, normalizedPosition),
            UserMarkerData _ => UserMarker.Create(_map, _mapImage.gameObject, markerData, normalizedPosition),
            _ => null,
        };
    }

    public void AddMarker(MarkerData markerData)
    {
        if (_markers.ContainsKey(markerData))
            return;

        Manager.Instance.Context.Sprites.TryGetValue(markerData.SpriteName, out SpriteConfig spriteConfig);
        if (spriteConfig.Sprite == null)
            return;

        Vector2 normalizedPosition = Manager.Instance.Context.CurrentWorld.WorldPositionToMap(markerData.Position);
        Marker marker = CreateMarker(markerData, normalizedPosition);
        marker.SetScale(_mapImage.transform.localScale.x);

        switch (marker)
        {
            case UserMarker userMarker:
                userMarker.RemoveMarkerEvent += markerData => RemoveMarkerEvent?.Invoke(markerData);
                break;
        }

        _markers.Add(markerData, marker);
    }

    public void RemoveMarker(MarkerData markerData)
    {
        _markers.TryGetValue(markerData, out Marker marker);
        if (marker == null)
            return;

        _markers.Remove(markerData);
        Destroy(marker.gameObject);
    }

    protected Vector2 GetCursorPosition(RectTransform transform)
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        RectTransformUtility.ScreenPointToLocalPointInRectangle(transform, mousePosition, null, out Vector2 cursorPosition);
        return cursorPosition;
    }
}