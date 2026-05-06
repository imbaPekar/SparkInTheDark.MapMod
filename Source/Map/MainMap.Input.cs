using UnityEngine;
using UnityEngine.InputSystem;

partial class MainMap : BaseMap
{
    private bool _isDragging = false;

    private float _minScale = 1.0f;
    private float _maxScale = 10f;
    private float _zoomSpeed = 6f;
    private float _targetScale = 1f;

    private Vector2 _lastCursorPosition;

    public event Action<MarkerData> AddMarkerEvent;

    private void InputMarker()
    {
        Manager manager = Manager.Instance;

        if (Mouse.current.middleButton.wasReleasedThisFrame)
        {
            ResetScaleAndDrag();
        }

        RectTransform mapTransform = (RectTransform)_mapImage.transform;

        foreach ((Key key, MarkerConfig markerConfig) in manager.Context.Markers)
        {
            if (!Keyboard.current[key].wasReleasedThisFrame)
                continue;

            Vector2 mousePosition = Mouse.current.position.ReadValue();
            RectTransformUtility.ScreenPointToLocalPointInRectangle(mapTransform, mousePosition, null, out Vector2 cursorPosition);

            Vector2 normalizedPosition = (Vector2.one - mapTransform.pivot) + cursorPosition / mapTransform.rect.size;

            UserMarkerData markerData = new()
            {
                Position = Manager.Instance.Context.CurrentWorld.MapToWorldPosition(normalizedPosition),
                Color = Color.white,
                SpriteName = markerConfig.Name,
                Sprite = markerConfig.SpriteConfig.Sprite,
            };

            AddMarkerEvent?.Invoke(markerData);
        }
    }

    private void ResetScaleAndDrag()
    {
        _targetScale = 1.0f;

        RectTransform mapTransform = (RectTransform)_mapImage.transform;
        mapTransform.localScale = Vector2.one;
        mapTransform.anchoredPosition = Vector2.zero;
        UpdateMarkersZoom();
    }

    private void InputZoom()
    {
        float scroll = Mouse.current.scroll.ReadValue().y / 120f;
        if (Mathf.Abs(scroll) <= 0.01f)
            return;

        _targetScale *= Mathf.Pow(1.1f, scroll * _zoomSpeed * 0.1f);
        _targetScale = Mathf.Clamp(_targetScale, _minScale, _maxScale);

        RectTransform mapTransform = (RectTransform)_mapImage.transform;

        // zoom at cursor
        {
            float progression = _targetScale / mapTransform.localScale.x;
            Vector2 position = mapTransform.anchoredPosition * progression + GetCursorPosition((RectTransform)_map.transform) * (1.0f - progression);
            mapTransform.anchoredPosition = ClamMapMovement(position);
        }

        mapTransform.localScale = new Vector2(_targetScale, _targetScale);

        UpdateMarkersZoom();
    }

    private void InputDrag()
    {
        RectTransform mapTransform = (RectTransform)_mapImage.transform;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            _isDragging = true;

            Vector2 mousePosition = Mouse.current.position.ReadValue();
            _lastCursorPosition = GetCursorPosition((RectTransform)_map.transform);
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            _isDragging = false;
        }

        if (_isDragging)
        {
            Vector2 cursorPosition = GetCursorPosition((RectTransform)_map.transform);

            Vector2 movement = cursorPosition - _lastCursorPosition;
            if (movement.sqrMagnitude > 0.01f)
            {
                mapTransform.anchoredPosition = ClamMapMovement(mapTransform.anchoredPosition + movement);
            }

            _lastCursorPosition = cursorPosition;
        }
    }

    private Vector2 ClamMapMovement(Vector2 position)
    {
        RectTransform mapTransform = (RectTransform)_mapImage.transform;

        Vector2 size = mapTransform.rect.size * mapTransform.localScale * 0.5f;
        position.x = Mathf.Clamp(position.x, -size.x, +size.x);
        position.y = Mathf.Clamp(position.y, -size.y, +size.y);
        return position;
    }

    public void UpdateMarkersZoom()
    {
        foreach (Marker marker in _markers.Values)
        {
            marker.SetScale(_targetScale);
        }

        _markerPlayer.SetScale(_targetScale);
    }
}