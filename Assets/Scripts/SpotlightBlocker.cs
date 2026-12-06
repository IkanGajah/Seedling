using UnityEngine;

public class SpotlightBlocker : MonoBehaviour, ICanvasRaycastFilter
{
    [SerializeField] private RectTransform spotlightRect;

    public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
    {
        if (spotlightRect == null || !spotlightRect.gameObject.activeInHierarchy)
            return true;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            spotlightRect, screenPoint, eventCamera, out Vector2 local);

        float radius = Mathf.Min(spotlightRect.rect.width, spotlightRect.rect.height) * 0.5f;
        bool insideHole = (local - spotlightRect.rect.center).sqrMagnitude <= radius * radius;

        return !insideHole;
    }
}