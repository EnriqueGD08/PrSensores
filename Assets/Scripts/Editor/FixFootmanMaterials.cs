using UnityEditor;
using UnityEngine;

public static class FixFootmanMaterials
{
    [MenuItem("Practica/Convertir materiales Footman a URP")]
    public static void Fix()
    {
        var lit = Shader.Find("Universal Render Pipeline/Lit");
        int n = 0;
        foreach (var guid in AssetDatabase.FindAssets("t:Material", new[] { "Assets/Footman" }))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null || m.shader == null) continue;
            var name = m.shader.name;
            if (name.StartsWith("Universal Render Pipeline") || name.StartsWith("Skybox") || name.StartsWith("Hidden")) continue;
            var tex = m.HasProperty("_MainTex") ? m.GetTexture("_MainTex") : null;
            var col = m.HasProperty("_Color") ? m.GetColor("_Color") : Color.white;
            Debug.Log($"Convertir {path}: {name} -> URP/Lit");
            m.shader = lit;
            if (tex != null) m.SetTexture("_BaseMap", tex);
            m.SetColor("_BaseColor", col);
            EditorUtility.SetDirty(m);
            n++;
        }
        AssetDatabase.SaveAssets();
        Debug.Log("Materiales convertidos: " + n);
    }

    public static void Run() { Fix(); ApkBuilder.BuildAll(); }
}
