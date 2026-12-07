using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace WorkFolder.PJH._00.Scripts.UI
{
    [AddComponentMenu("UI/Start Menu Button")]
    public class StartMenuButton : Button
    {
        private static readonly Color HoverFill = new Color32(78, 29, 34, 245);
        private static readonly Color PressedFill = new Color32(108, 42, 47, 250);
        private static readonly Color AccentColor = new Color32(255, 224, 171, 255);

        private Image highlight;
        private bool pointerOver;

        protected override void Awake()
        {
            base.Awake();
            if (!Application.isPlaying)
                return;

            highlight = CreateDecoration("Hover Fill", transform, HoverFill);
            RectTransform fill = highlight.rectTransform;
            fill.SetAsFirstSibling();
            fill.anchorMin = Vector2.zero;
            fill.anchorMax = Vector2.one;
            fill.offsetMin = new Vector2(2f, 2f);
            fill.offsetMax = new Vector2(-2f, -2f);

            RectTransform accent = CreateDecoration("Hover Marker", fill, AccentColor).rectTransform;
            accent.anchorMin = Vector2.zero;
            accent.anchorMax = new Vector2(0f, 1f);
            accent.offsetMin = new Vector2(0f, 1f);
            accent.offsetMax = new Vector2(7f, -1f);

            highlight.gameObject.SetActive(false);
        }

        public override void OnPointerEnter(PointerEventData eventData)
        {
            pointerOver = true;
            base.OnPointerEnter(eventData);
        }

        public override void OnPointerExit(PointerEventData eventData)
        {
            pointerOver = false;
            base.OnPointerExit(eventData);
        }

        protected override void OnDisable()
        {
            pointerOver = false;
            if (highlight != null)
                highlight.gameObject.SetActive(false);

            base.OnDisable();
        }

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            base.DoStateTransition(state, instant);
            if (highlight == null)
                return;

            bool visible = pointerOver && IsInteractable() && IsActive();
            if (highlight.gameObject.activeSelf != visible)
                highlight.gameObject.SetActive(visible);

            if (visible)
                highlight.color = state == SelectionState.Pressed ? PressedFill : HoverFill;
        }

        private static Image CreateDecoration(string objectName, Transform parent, Color color)
        {
            var decoration = new GameObject(objectName, typeof(RectTransform), typeof(Image));
            decoration.layer = parent.gameObject.layer;
            decoration.transform.SetParent(parent, false);

            Image image = decoration.GetComponent<Image>();
            image.raycastTarget = false;
            image.color = color;
            return image;
        }
    }
}
