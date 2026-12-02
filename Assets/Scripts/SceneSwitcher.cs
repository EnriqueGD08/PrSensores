using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Boton "Cambiar escena" (arriba a la derecha) para alternar Sensores / Personaje en el movil.</summary>
public static class SceneSwitcher
{
    static GameObject root;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        if (root != null) return;
        root = new GameObject("SceneSwitcher");
        Object.DontDestroyOnLoad(root);
        if (Object.FindFirstObjectByType<EventSystem>() == null)
            root.AddComponent<EventSystem>().gameObject.AddComponent<InputSystemUIInputModule>();
        var canvas = root.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 100;
        var scaler = root.AddComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1920, 1080);
        root.AddComponent<GraphicRaycaster>();
        var b = new GameObject("Boton", typeof(Image), typeof(Button)); b.transform.SetParent(root.transform, false);
        b.GetComponent<Image>().color = new Color(0, 0, 0, 0.6f);
        var rt = b.GetComponent<RectTransform>(); rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1, 1);
        rt.anchoredPosition = new Vector2(-20, -20); rt.sizeDelta = new Vector2(300, 90);
        var t = new GameObject("Texto", typeof(Text)); t.transform.SetParent(b.transform, false);
        var txt = t.GetComponent<Text>(); txt.text = "Cambiar escena"; txt.alignment = TextAnchor.MiddleCenter; txt.fontSize = 34; txt.color = Color.white;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var trt = txt.rectTransform; trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one; trt.offsetMin = trt.offsetMax = Vector2.zero;
        b.GetComponent<Button>().onClick.AddListener(() =>
        {
            int n = SceneManager.sceneCountInBuildSettings;
            if (n > 1) SceneManager.LoadScene((SceneManager.GetActiveScene().buildIndex + 1) % n);
        });
    }
}
