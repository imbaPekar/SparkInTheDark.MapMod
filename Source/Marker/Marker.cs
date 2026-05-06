using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public abstract class Marker : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private GameObject Title;

    protected static TType Create<TType>(GameObject goMap, GameObject goParent, MarkerData markerData, Vector2 normalizedPosition) where TType : Marker
    {
        RectTransform mapTransform = (RectTransform)goMap?.transform;
        if (mapTransform == null)
            return null;

        RectTransform parentTransform = (RectTransform)goParent?.transform;
        if (parentTransform == null)
            return null;

        TType result;

        GameObject goMarker = new($"Marker.{markerData.Title}");
        goMarker.transform.parent = parentTransform;
        {
            RectTransform transform = goMarker.AddComponent<RectTransform>();
            transform.sizeDelta = new Vector2(6, 6);
            transform.anchoredPosition = normalizedPosition * mapTransform.rect.size - mapTransform.rect.size / 2;

            Image image = goMarker.AddComponent<Image>();
            image.sprite = markerData.Sprite;
            image.color = markerData.Color;

            result = goMarker.AddComponent<TType>();
        }

        GameObject goTitle = new("Title");
        goTitle.transform.parent = goMarker.transform;
        {
            RectTransform transform = goTitle.AddComponent<RectTransform>();
            transform.sizeDelta = new Vector2(0f, 0f);
            transform.anchorMin = new Vector2(0.5f, 0.0f);
            transform.anchorMax = new Vector2(0.5f, 0.0f);
            transform.anchoredPosition = new Vector2(0f, 0f);
            transform.pivot = new Vector2(0.5f, 1.0f);

            Text title = goTitle.AddComponent<Text>();
            title.text = markerData.Name;
            title.font = Utils.GetGameFont();
            title.fontSize = 6;
            title.color = Color.white;
            title.fontStyle = FontStyle.Normal;
            title.alignment = TextAnchor.MiddleCenter;

            if (string.IsNullOrEmpty(title.text))
            {
                title.enabled = false;
            }

            ContentSizeFitter contentSizeFilter = goTitle.AddComponent<ContentSizeFitter>();
            contentSizeFilter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            contentSizeFilter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            goTitle.SetActive(false);
        }

        result.Title = goTitle;

        return result;
    }

    private void OnDisable()
    {
        Title?.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Title?.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Title?.SetActive(false);
    }

    public void SetScale(float scale)
    {
        transform.localScale = Vector3.one / scale;
    }
}