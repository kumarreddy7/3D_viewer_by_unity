using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class UIManager : MonoBehaviour
{
    [Header("===== Theme Settings =====")]
    public bool isDarkMode = false;

    [Header("Light Theme Colors")]
    public Color lightBackground = new Color(0.94f, 0.95f, 0.97f);
    public Color lightButton = Color.white;
    public Color lightText = new Color(0.1f, 0.1f, 0.1f);
    public Color lightAccent = new Color(0.29f, 0.55f, 1f);

    [Header("Dark Theme Colors")]
    public Color darkBackground = new Color(0.12f, 0.13f, 0.15f);
    public Color darkButton = new Color(0.2f, 0.21f, 0.23f);
    public Color darkText = new Color(0.9f, 0.9f, 0.9f);
    public Color darkAccent = new Color(0.29f, 0.55f, 1f);

    [Header("UI References")]
    public List<Button> buttons = new List<Button>();
    public List<TMP_Text> texts = new List<TMP_Text>();
    public List<Image> panels = new List<Image>();

    [Header("Font Settings")]
    public TMP_FontAsset font;

    [Header("Animation Settings")]
    public float hoverScale = 1.05f;
    public float hoverSpeed = 0.15f;
    public float pressScale = 0.9f;

    private Dictionary<Button, Vector3> originalScales = new Dictionary<Button, Vector3>();

    void Start()
    {
        CacheButtonScales();
        ApplyTheme();
        AttachHoverAnimations();
    }

    void CacheButtonScales()
    {
        foreach (var btn in buttons)
        {
            if (btn != null)
                originalScales[btn] = btn.transform.localScale;
        }
    }

    // Toggle between light and dark themes
    public void ToggleTheme()
    {
        isDarkMode = !isDarkMode;
        ApplyTheme();
    }

    // Apply theme to all registered UI elements
    void ApplyTheme()
    {
        var bgColor = isDarkMode ? darkBackground : lightBackground;
        var btnColor = isDarkMode ? darkButton : lightButton;
        var txtColor = isDarkMode ? darkText : lightText;

        // Change Camera background if 2D UI Scene
        if (Camera.main)
            Camera.main.backgroundColor = bgColor;

        // Panels (like minimap or tool background)
        foreach (var p in panels)
        {
            if (p == null) continue;
            p.color = bgColor;
        }

        // Buttons
        foreach (var b in buttons)
        {
            if (b == null) continue;
            var img = b.GetComponent<Image>();
            if (img) img.color = btnColor;

            var txt = b.GetComponentInChildren<TMP_Text>();
            if (txt)
            {
                txt.color = txtColor;
                if (font) txt.font = font;
            }
        }

        // Texts
        foreach (var t in texts)
        {
            if (t == null) continue;
            t.color = txtColor;
            if (font) t.font = font;
        }
    }

    // Attach hover + press animations to all buttons
    void AttachHoverAnimations()
    {
        foreach (var btn in buttons)
        {
            if (btn == null) continue;

            var trigger = btn.gameObject.AddComponent<UIEventListener>();
            trigger.manager = this;
        }
    }

    // Internal helper class for hover/press events
    private class UIEventListener : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        public UIManager manager;

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (manager.originalScales.TryGetValue(GetComponent<Button>(), out Vector3 original))
                transform.DOScale(original * manager.hoverScale, manager.hoverSpeed).SetEase(Ease.OutQuad);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (manager.originalScales.TryGetValue(GetComponent<Button>(), out Vector3 original))
                transform.DOScale(original, manager.hoverSpeed).SetEase(Ease.OutQuad);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (manager.originalScales.TryGetValue(GetComponent<Button>(), out Vector3 original))
                transform.DOScale(original * manager.pressScale, manager.hoverSpeed).SetEase(Ease.OutCubic);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (manager.originalScales.TryGetValue(GetComponent<Button>(), out Vector3 original))
                transform.DOScale(original, manager.hoverSpeed).SetEase(Ease.OutCubic);
        }
    }
}