using UnityEngine;
using UnityEngine.UI;

public class PlayerMarker : Marker
{
    public RectTransform MapTransform;
    private RectTransform _markerTransform;

    private void Awake()
    {
        _markerTransform = (RectTransform)transform;

        if (MapTransform == null)
        {
            MapTransform = (RectTransform)transform.parent;
        }
    }

    public static PlayerMarker Create(GameObject goParent)
    {
        if (goParent == null)
            return null;

        if (MainChar.Instance == null)
            return null;

        Context context = Manager.Instance.Context;

        GameObject goMarkerPlayer = new("Marker.Player");
        goMarkerPlayer.transform.parent = goParent.transform;
        {
            RectTransform transform = goMarkerPlayer.AddComponent<RectTransform>();
            transform.sizeDelta = new Vector2(10, 10);
            transform.anchorMin = new Vector2(0, 0);
            transform.anchorMax = new Vector2(0, 0);
            transform.anchoredPosition = new Vector2(0, 0);
            transform.pivot = new Vector2(0.5f, 0.5f);

            Image playerImage = goMarkerPlayer.AddComponent<Image>();
            playerImage.sprite = context.PlayerArrowSprite.Sprite;
            playerImage.color = Utils.HexToColor("#AA883F");

            PlayerMarker mapPlayer = goMarkerPlayer.AddComponent<PlayerMarker>();
            mapPlayer.MapTransform = (RectTransform)goParent.transform;
            mapPlayer.UpdateIconPosition();
        }

        return goMarkerPlayer.GetComponent<PlayerMarker>();
    }

    private  void Update()
    {
        UpdateIconPosition();
    }

    private void UpdateIconPosition()
    {
        if (MapTransform == null)
            return;

        MainChar mainChar = MainChar.Instance;
        if (mainChar == null)
            return;

        WorldConfig worldConfig = Manager.Instance?.Context?.CurrentWorld;
        if (worldConfig == null)
            return;

        gameObject.transform.SetAsLastSibling();

        Vector3 playerPosition = mainChar.transform.position;
        Vector2 playerPosition2D = new(playerPosition.x, playerPosition.z);

        float normX = Mathf.InverseLerp(worldConfig.Bounds.min.x, worldConfig.Bounds.max.x, playerPosition2D.x);
        normX = Mathf.Clamp01(normX);

        float normY = Mathf.InverseLerp(worldConfig.Bounds.min.y, worldConfig.Bounds.max.y, playerPosition2D.y);            
        normY = Mathf.Clamp01(normY);

        Vector2 mapSize = MapTransform.rect.size;
        Vector2 anchoredPos = new(normX * mapSize.x, normY * mapSize.y);

        _markerTransform.anchoredPosition = anchoredPos;

        float yaw = mainChar.transform.eulerAngles.y;
        _markerTransform.localRotation = Quaternion.Euler(0, 0, -yaw + worldConfig.RotationOffset);
    }
}