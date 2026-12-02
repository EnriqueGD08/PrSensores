using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Anade un escenario con referencias visuales a la escena Personaje (suelo a cuadros, columnas N/E/S/O y objetos).</summary>
public static class ScenarioBuilder
{
    const string Dir = "Assets/Escenario";

    [MenuItem("Practica/Construir escenario")]
    public static void Build()
    {
        System.IO.Directory.CreateDirectory(Dir);
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Personaje.unity", OpenSceneMode.Single);
        var old = GameObject.Find("Escenario"); if (old) Object.DestroyImmediate(old);
        var root = new GameObject("Escenario");

        // Suelo a cuadros
        var ground = GameObject.Find("Suelo");
        if (ground)
        {
            var mat = Mat("Suelo", Color.white, Checker());
            mat.SetTextureScale("_BaseMap", new Vector2(40, 40));
            ground.GetComponent<Renderer>().sharedMaterial = mat;
        }

        // Columnas cardinales: N rojo (+Z), E amarillo (+X), S azul (-Z), O verde (-X)
        Pillar(root, "N", new Vector3(0, 0, 40), Color.red);
        Pillar(root, "E", new Vector3(40, 0, 0), Color.yellow);
        Pillar(root, "S", new Vector3(0, 0, -40), new Color(.2f, .4f, 1f));
        Pillar(root, "O", new Vector3(-40, 0, 0), Color.green);

        // Objetos repartidos (semilla fija para que sea siempre igual)
        var rnd = new System.Random(7);
        var colors = new[] { Color.red, Color.yellow, Color.cyan, Color.magenta, new Color(1, .5f, 0), Color.white, Color.green };
        for (int i = 0; i < 60; i++)
        {
            float ang = (float)(rnd.NextDouble() * Mathf.PI * 2), r = 6 + (float)rnd.NextDouble() * 60;
            var pos = new Vector3(Mathf.Sin(ang) * r, 0, Mathf.Cos(ang) * r);
            if (pos.magnitude < 5) continue;
            var type = i % 3 == 0 ? PrimitiveType.Cylinder : i % 3 == 1 ? PrimitiveType.Cube : PrimitiveType.Sphere;
            var o = GameObject.CreatePrimitive(type); o.transform.SetParent(root.transform);
            float h = 1 + (float)rnd.NextDouble() * 3;
            o.transform.localScale = new Vector3(1 + (float)rnd.NextDouble() * 1.5f, h, 1 + (float)rnd.NextDouble() * 1.5f);
            o.transform.position = pos + Vector3.up * h * (type == PrimitiveType.Cylinder ? 1f : .5f);
            o.GetComponent<Renderer>().sharedMaterial = Mat("Obj" + (i % colors.Length), colors[i % colors.Length], null);
            Object.DestroyImmediate(o.GetComponent<Collider>());
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Escenario construido");
    }

    static void Pillar(GameObject root, string label, Vector3 pos, Color c)
    {
        var p = GameObject.CreatePrimitive(PrimitiveType.Cylinder); p.name = "Columna" + label; p.transform.SetParent(root.transform);
        p.transform.localScale = new Vector3(3, 8, 3); p.transform.position = pos + Vector3.up * 8;
        p.GetComponent<Renderer>().sharedMaterial = Mat("Col" + label, c, null);
        Object.DestroyImmediate(p.GetComponent<Collider>());
        var t = new GameObject("Letra" + label, typeof(TextMesh), typeof(MeshRenderer)); t.transform.SetParent(root.transform);
        var tm = t.GetComponent<TextMesh>(); tm.text = label; tm.fontSize = 120; tm.characterSize = 0.5f; tm.anchor = TextAnchor.MiddleCenter; tm.color = Color.white;
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); tm.font = font;
        t.GetComponent<MeshRenderer>().sharedMaterial = font.material;
        t.transform.position = pos + Vector3.up * 19;
        t.transform.rotation = Quaternion.LookRotation(t.transform.position - new Vector3(0, 19, 0)); // mira hacia el centro
        t.transform.rotation = Quaternion.LookRotation(new Vector3(0, 19, 0) - t.transform.position) * Quaternion.Euler(0, 180, 0);
    }

    static Material Mat(string name, Color c, Texture2D tex)
    {
        var path = $"{Dir}/{name}.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, path); }
        m.shader = Shader.Find("Universal Render Pipeline/Lit");
        m.SetColor("_BaseColor", c);
        if (tex != null) m.SetTexture("_BaseMap", tex);
        EditorUtility.SetDirty(m);
        return m;
    }

    static Texture2D Checker()
    {
        var path = $"{Dir}/cuadricula.png";
        if (!System.IO.File.Exists(path))
        {
            const int n = 512, cell = 64;
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
                t.SetPixel(x, y, ((x / cell + y / cell) % 2 == 0) ? new Color(.85f, .85f, .85f) : new Color(.25f, .45f, .3f));
            System.IO.File.WriteAllBytes(path, t.EncodeToPNG());
            Object.DestroyImmediate(t);
            AssetDatabase.ImportAsset(path);
        }
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        imp.wrapMode = TextureWrapMode.Repeat; imp.filterMode = FilterMode.Bilinear; imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    public static void Run() { Build(); ApkBuilder.Build(); } // Build(), no BuildAll(): BuildAll regenera las escenas
}
