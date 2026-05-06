using UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

partial class MainMap : BaseMap
{
    public override bool Active
    {
        get => base.Active;
        set
        {
            ResetScaleAndDrag();
            base.Active = value;
        }
    }

    private void Awake()
    {
        CreateMap();
    }

    private void Update()
    {
        InputMarker();
        InputZoom();
        InputDrag();
    }

    public static MainMap Create(string name, GameObject goParent = null)
    {
        GameObject gameObject = new(name);
        gameObject.transform.parent = goParent.transform;
        return gameObject.AddComponent<MainMap>();
    }

    private void CreateMap()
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

        GameObject goBackground1 = new("Background1");
        goBackground1.transform.parent = gameObject.transform;
        {
            RectTransform transform = goBackground1.AddComponent<RectTransform>();
            transform.pivot = new Vector2(0.5f, 0.5f);
            transform.anchorMin = new Vector2(0f, 0f);
            transform.anchorMax = new Vector2(1f, 1f);
            transform.offsetMin = Vector2.zero;
            transform.offsetMax = Vector2.zero;

            Image image = goBackground1.AddComponent<Image>();
            image.color = Utils.HexToColor("#000000");
        }

        GameObject goBackground2 = new("Background2");
        goBackground2.transform.parent = gameObject.transform;
        {
            RectTransform transform = goBackground2.AddComponent<RectTransform>();
            transform.sizeDelta = new Vector2(600f, 600f);
            transform.anchoredPosition = new Vector2(0f, 0f);
            transform.pivot = new Vector2(0.5f, 0.5f);

            Image image = goBackground2.AddComponent<Image>();
            image.sprite = context.BackgroundSprite.Sprite;
            image.color = Utils.HexToColor("#000000");
        }

        GameObject goMap = new("Map");
        goMap.transform.parent = gameObject.transform;
        {
            RectTransform transform = goMap.AddComponent<RectTransform>();
            transform.sizeDelta = new Vector2(400f, 400f);
            transform.anchoredPosition = new Vector2(0f, 0f);
            transform.pivot = new Vector2(0.5f, 0.5f);
        }
        _map = goMap;

        GameObject goMapImage = new("Map.Image");
        goMapImage.transform.parent = goMap.transform;
        {
            RectTransform transform = goMapImage.AddComponent<RectTransform>();
            transform.sizeDelta = new Vector2(0f, 0f);
            transform.anchorMin = new Vector2(0f, 0f);
            transform.anchorMax = new Vector2(1f, 1f);
            transform.anchoredPosition = new Vector2(0f, 0f);

            Image image = goMapImage.AddComponent<Image>();
            image.sprite = context.CurrentWorld?.Sprite;
            image.color = Utils.HexToColor("#C4DEFF");
        }
        _mapImage = goMapImage;

        GameObject goText = new("Map.Title");
        goText.transform.parent = goMap.transform;
        {
            RectTransform transform = goText.AddComponent<RectTransform>();
            transform.sizeDelta = new Vector2(160f, 50f);
            transform.pivot = new Vector2(0.5f, 0.5f);
            transform.anchorMin = new Vector2(0.5f, 1.0f);
            transform.anchorMax = new Vector2(0.5f, 1.0f);
            transform.anchoredPosition = new Vector2(0f, 10f);

            Text label = goText.AddComponent<Text>();
            label.text = LocalizationManager.Instance.CurrentLanguage == SystemLanguage.Russian ? "КАРТА" : "MAP";
            label.font = Utils.GetGameFont();
            label.fontStyle = FontStyle.Bold;
            label.fontSize = 14;
            label.color = Utils.HexToColor("#AA883F");
            label.fontStyle = FontStyle.Normal;
            label.alignment = TextAnchor.MiddleCenter;
        }

        GameObject goTopDivider = new("Map.Divider.Top");
        goTopDivider.transform.parent = goMap.transform;
        {
            RectTransform transform = goTopDivider.AddComponent<RectTransform>();
            transform.sizeDelta = new Vector2(0, 3);
            transform.anchorMin = new Vector2(0f, 1f);
            transform.anchorMax = new Vector2(1f, 1f);
            transform.anchoredPosition = new Vector2(0, 0);
            transform.pivot = new Vector2(0.5f, 0.5f);

            Image image = goTopDivider.AddComponent<Image>();
            image.sprite = context.LineSprite.Sprite;
        }

        GameObject goBottomDivider = new("Map.Divider.Bottom");
        goBottomDivider.transform.parent = goMap.transform;
        {
            RectTransform transform = goBottomDivider.AddComponent<RectTransform>();
            transform.sizeDelta = new Vector2(0, 3);
            transform.anchorMin = new Vector2(0f, 0f);
            transform.anchorMax = new Vector2(1f, 0f);
            transform.anchoredPosition = new Vector2(0, 0);
            transform.pivot = new Vector2(0.5f, 0.5f);

            Image image = goBottomDivider.AddComponent<Image>();
            image.sprite = context.LineSprite.Sprite;
        }

        CreateMapInputs(goMap);
        CreateMapLegend(goMap);

        _markerPlayer = PlayerMarker.Create(goMapImage);
    }

    private void CreateMapInputItem(GameObject goParent, string actionName, string inputName)
    {
        GameObject goItem = new($"Item.{actionName}");
        goItem.transform.parent = goParent.transform;
        {
            RectTransform transform = goItem.AddComponent<RectTransform>();
            transform.sizeDelta = new Vector2(10f, 10f);
            transform.anchoredPosition = new Vector2(0f, 0f);
            transform.pivot = new Vector2(0.5f, 0.5f);

            HorizontalLayoutGroup layout = goItem.AddComponent<HorizontalLayoutGroup>();
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            layout.spacing = 2f;
        }

        GameObject goAction = new("Item.Action");
        goAction.transform.parent = goItem.transform;
        {
            RectTransform transform = goAction.AddComponent<RectTransform>();
            transform.sizeDelta = new Vector2(10f, 10f);
            transform.pivot = new Vector2(0.0f, 0.5f);
            transform.anchorMin = new Vector2(0f, 0f);
            transform.anchorMax = new Vector2(0f, 1f);
            transform.anchoredPosition = new Vector2(20f, 0f);

            Text itemText = goAction.AddComponent<Text>();
            itemText.text = actionName;
            itemText.font = Utils.GetGameFont();
            itemText.fontSize = 8;
            itemText.fontStyle = FontStyle.Normal;
            itemText.alignment = TextAnchor.MiddleCenter;

            ContentSizeFitter contentSizeFilter = goAction.AddComponent<ContentSizeFitter>();
            contentSizeFilter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            contentSizeFilter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }

        GameObject goName = new("Item.Input");
        goName.transform.parent = goItem.transform;
        {
            RectTransform transform = goName.AddComponent<RectTransform>();
            transform.sizeDelta = new Vector2(10f, 10f);
            transform.anchoredPosition = new Vector2(0f, 0f);
            transform.pivot = new Vector2(0.5f, 0.5f);

            Text itemText = goName.AddComponent<Text>();
            itemText.text = $"[{inputName}]";
            itemText.font = Utils.GetGameFont();
            itemText.fontSize = 8;
            itemText.fontStyle = FontStyle.Normal;
            itemText.alignment = TextAnchor.MiddleCenter;

            ContentSizeFitter contentSizeFilter = goName.AddComponent<ContentSizeFitter>();
            contentSizeFilter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            contentSizeFilter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }
    }

    private void CreateMapInputs(GameObject goParent)
    {
        GameObject goInputs = new("Map.Controlls");
        goInputs.transform.parent = goParent.transform;
        {
            RectTransform transform = goInputs.AddComponent<RectTransform>();
            transform.sizeDelta = new Vector2(0f, 0f);
            transform.pivot = new Vector2(0.5f, 0.0f);
            transform.anchorMin = new Vector2(0f, 0f);
            transform.anchorMax = new Vector2(1f, 0f);
            transform.anchoredPosition = new Vector2(0f, 5f);

            HorizontalLayoutGroup layout = goInputs.AddComponent<HorizontalLayoutGroup>();
            layout.childControlWidth = true;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            layout.spacing = 20f;

            ContentSizeFitter contentSizeFilter = goInputs.AddComponent<ContentSizeFitter>();
            contentSizeFilter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            contentSizeFilter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }

        CreateMapInputItem(goInputs, "Drag", "LMB");
        CreateMapInputItem(goInputs, "Reset", "MMB");
        CreateMapInputItem(goInputs, "Marker Remove", "RMB");
    }

    private void CreateLegendItem(MarkerConfig markerConfig, Transform parentTransform)
    {
        if (markerConfig?.SpriteConfig == null)
            return;

        if (parentTransform == null)
            return;

        GameObject goItem = new($"Item.{markerConfig.SpriteConfig.Name}");
        goItem.transform.parent = parentTransform;
        {
            RectTransform transform = goItem.AddComponent<RectTransform>();
            transform.sizeDelta = new Vector2(10f, 10f);
            transform.pivot = new Vector2(0.5f, 0.5f);
            transform.anchoredPosition = new Vector2(0f, 0f);

            HorizontalLayoutGroup layout = goItem.AddComponent<HorizontalLayoutGroup>();
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            layout.spacing = 5f;
        }

        GameObject goImage = new("Item.Image");
        goImage.transform.parent = goItem.transform;
        {
            RectTransform transform = goImage.AddComponent<RectTransform>();
            transform.sizeDelta = new Vector2(10f, 10f);
            transform.pivot = new Vector2(0.5f, 0.5f);
            transform.anchoredPosition = new Vector2(0f, 0f);

            Image image = goImage.AddComponent<Image>();
            image.sprite = markerConfig.SpriteConfig.Sprite;
        }

        GameObject goTitle = new("Item.Title");
        goTitle.transform.parent = goItem.transform;
        {
            RectTransform transform = goTitle.AddComponent<RectTransform>();
            transform.sizeDelta = new Vector2(10f, 10f);
            transform.pivot = new Vector2(0.0f, 0.5f);
            transform.anchorMin = new Vector2(0f, 0f);
            transform.anchorMax = new Vector2(1f, 1f);
            transform.anchoredPosition = new Vector2(20f, 0f);

            Text title = goTitle.AddComponent<Text>();
            title.text = $"[{Enum.GetName(typeof(Key), markerConfig.Key)}]";
            title.font = Utils.GetGameFont();
            title.fontSize = 8;
            title.fontStyle = FontStyle.Normal;
            title.alignment = TextAnchor.MiddleCenter;

            ContentSizeFitter contentSizeFilter = goTitle.AddComponent<ContentSizeFitter>();
            contentSizeFilter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            contentSizeFilter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }
    }

    private void CreateMapLegend(GameObject goParent)
    {
        GameObject goLegend = new("Map.Legend");
        goLegend.transform.parent = goParent.transform;
        {
            RectTransform transform = goLegend.AddComponent<RectTransform>();
            transform.sizeDelta = new Vector2(0f, 0f);
            transform.pivot = new Vector2(0.5f, 1.0f);
            transform.anchorMin = new Vector2(0f, 0f);
            transform.anchorMax = new Vector2(1f, 0f);
            transform.anchoredPosition = new Vector2(0f, -5f);

            HorizontalLayoutGroup layout = goLegend.AddComponent<HorizontalLayoutGroup>();
            layout.childControlWidth = true;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            layout.spacing = 20f;

            ContentSizeFitter contentSizeFilter = goLegend.AddComponent<ContentSizeFitter>();
            contentSizeFilter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            contentSizeFilter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }

        Context context = Manager.Instance.Context;
        foreach ((_, MarkerConfig markerConfig) in context.Markers)
        {
            CreateLegendItem(markerConfig, goLegend.transform);
        }
    }
}