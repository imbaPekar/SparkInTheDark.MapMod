using UnityEngine;
using UnityEngine.UI;

class MiniMap : BaseMap
{
    public static MiniMap Create(string name, GameObject goParent = null)
    {
        GameObject gameObject = new(name);
        gameObject.transform.parent = goParent.transform;
        return gameObject.AddComponent<MiniMap>();
    }

    protected void Awake()
    {
        Context context = Manager.Instance.Context;

        {
            Canvas canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler canvasScaler = gameObject.AddComponent<CanvasScaler>();
            canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            canvasScaler.matchWidthOrHeight = 0.5f;
            canvasScaler.scaleFactor = 1f;
            canvasScaler.referencePixelsPerUnit = 100f;
            canvasScaler.referenceResolution = new Vector2(800, 600);

            gameObject.AddComponent<GraphicRaycaster>();
        }

        GameObject goMask = new("Mask");
        goMask.transform.parent = gameObject.transform;
        {
            RectTransform transform = goMask.AddComponent<RectTransform>();
            transform.sizeDelta = new Vector2(150, 150);
            transform.pivot = new Vector2(0.5f, 0.5f);
            transform.anchorMin = new Vector2(0f, 1f);
            transform.anchorMax = new Vector2(0f, 1f);
            transform.anchoredPosition = new Vector2(75, -75);

            RectMask2D mask = goMask.AddComponent<RectMask2D>();
            mask.softness = new Vector2Int(50, 50);
        }

        GameObject goMap = new("Map");
        goMap.transform.parent = goMask.transform;
        {
            RectTransform transform = goMap.AddComponent<RectTransform>();
            transform.sizeDelta = new Vector2(800, 800);
            transform.anchoredPosition = new Vector2(0, 0);
            transform.pivot = new Vector2(0.5f, 0.5f);
        }
        _map = goMap;

        GameObject goMapImage = new("Map.Image");
        goMapImage.transform.parent = goMap.transform;
        {
            RectTransform transform = goMapImage.AddComponent<RectTransform>();
            transform.anchorMin = new Vector2(0f, 0f);
            transform.anchorMax = new Vector2(1f, 1f);
            transform.anchoredPosition = new Vector2(0f, 0f);
            transform.sizeDelta = new Vector2(0f, 0f);

            Image image = goMapImage.AddComponent<Image>();
            image.sprite = context.CurrentWorld?.Sprite;
            image.color = Utils.HexToColor("#C4DEFF");
        }
        _mapImage = goMapImage;

        _markerPlayer = PlayerMarker.Create(goMapImage);
    }

    void LateUpdate()
    {
        RectTransform markerPlayerTransform = (RectTransform)_markerPlayer?.transform;
        if (markerPlayerTransform == null)
            return;

        Context context = Manager.Instance.Context;

        RectTransform mapTransform = (RectTransform)_mapImage.transform;

        if (context.MiniMapConfig.RotateWithPlayer)
        {
            Quaternion targetRotation = Quaternion.Euler(0, 0, Camera.main.transform.eulerAngles.y + context.CurrentWorld.RotationOffset);
            Vector3 targetPosition = -(targetRotation * markerPlayerTransform.localPosition);

            mapTransform.localPosition = targetPosition;
            mapTransform.localRotation = targetRotation;
        }
        else
        {
            mapTransform.localRotation = Quaternion.identity;
            mapTransform.localPosition = -markerPlayerTransform.localPosition;
        }
    }
}