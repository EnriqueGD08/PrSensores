using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class PracticeBuilder
{
    [MenuItem("Practica/Construir escenas")]
    public static void Build()
    {
        System.IO.Directory.CreateDirectory("Assets/Animation");
        var ctrl = BuildController();
        BuildSensorsScene();
        BuildCharacterScene(ctrl);
        EditorBuildSettings.scenes = new[] {
            new EditorBuildSettingsScene("Assets/Scenes/Sensores.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Personaje.unity", true) };
        AssetDatabase.SaveAssets();
    }

    static AnimatorController BuildController()
    {
        const string path = "Assets/Animation/Personaje.controller";
        AssetDatabase.DeleteAsset(path);
        foreach (var f in System.IO.Directory.GetFiles("Assets/Animation", "*.anim")) AssetDatabase.DeleteAsset(f.Replace("\\", "/"));
        var c = AnimatorController.CreateAnimatorControllerAtPath(path);
        foreach (var f in new[] { "Forward", "Side" }) c.AddParameter(f, AnimatorControllerParameterType.Float);
        c.AddParameter("Moving", AnimatorControllerParameterType.Bool);
        c.AddParameter("Dead", AnimatorControllerParameterType.Bool);
        foreach (var t in new[] { "Attack", "Jump", "Death" }) c.AddParameter(t, AnimatorControllerParameterType.Trigger);
        var sm = c.layers[0].stateMachine;
        var idle = sm.AddState("Idle"); sm.defaultState = idle;
        // nombre, condiciones (Forward min/max, Side min/max)
        var run = new (string n, float fMin, float fMax, float sMin, float sMax)[] {
            ("RunForward", .1f, 9, -.1f, .1f), ("RunBackward", -9, -.1f, -.1f, .1f),
            ("RunLeft", -.1f, .1f, -9, -.1f), ("RunRight", -.1f, .1f, .1f, 9),
            ("RunForwardLeft", .1f, 9, -9, -.1f), ("RunForwardRight", .1f, 9, .1f, 9) };
        foreach (var r in run)
        {
            var s = sm.AddState(r.n);
            var t = idle.AddTransition(s); t.hasExitTime = false; t.duration = .1f; Cond(t, r);
            var back = s.AddTransition(idle); back.hasExitTime = false; back.duration = .1f;
            back.AddCondition(AnimatorConditionMode.IfNot, 0, "Moving");
        }
        // Un solo disparo: Attack / Jump desde cualquier estado, vuelven a Idle al terminar
        foreach (var n in new[] { "Attack", "Jump" })
        {
            var s = sm.AddState(n);
            var t = sm.AddAnyStateTransition(s); t.hasExitTime = false; t.duration = .05f; t.AddCondition(AnimatorConditionMode.If, 0, n);
            var back = s.AddTransition(idle); back.hasExitTime = true; back.exitTime = .9f; back.duration = .1f;
        }
        var death = sm.AddState("Death");
        var td = sm.AddAnyStateTransition(death); td.hasExitTime = false; td.AddCondition(AnimatorConditionMode.If, 0, "Death");
        var tr = death.AddTransition(idle); tr.hasExitTime = false; tr.AddCondition(AnimatorConditionMode.IfNot, 0, "Dead");
        AssignClips(sm);
        return c;
    }

    static AnimationClip Clip(string file)
    {
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath("Assets/Footman/Animations/" + file))
            if (o is AnimationClip ac && !ac.name.StartsWith("__preview__")) return ac;
        Debug.LogWarning("Clip no encontrado: " + file);
        return null;
    }

    // Asigna los clips del Footman (practica 3). No hay clips laterales ni de salto: se reutilizan Run/Walk y Victory.
    static void AssignClips(AnimatorStateMachine sm)
    {
        var map = new System.Collections.Generic.Dictionary<string, (string file, float speed)> {
            { "Idle", ("Footman_Idle.fbx", 1) }, { "RunForward", ("Footman_Run.fbx", 1) },
            { "RunBackward", ("Footman_Run.fbx", -1) }, { "RunLeft", ("Footman_Walk.fbx", 1) },
            { "RunRight", ("Footman_Walk.fbx", 1) }, { "RunForwardLeft", ("Footman_Run.fbx", 1) },
            { "RunForwardRight", ("Footman_Run.fbx", 1) }, { "Attack", ("Footman_Attack01.fbx", 1) },
            { "Jump", ("Footman_Victory.fbx", 1) }, { "Death", ("Footman_Death.fbx", 1) } };
        foreach (var cs in sm.states)
            if (map.TryGetValue(cs.state.name, out var m)) { cs.state.motion = Clip(m.file); cs.state.speed = m.speed; }
    }

    static void Cond(AnimatorStateTransition t, (string n, float fMin, float fMax, float sMin, float sMax) r)
    {
        // Las condiciones de un mismo transition se combinan con AND
        t.AddCondition(AnimatorConditionMode.Greater, r.fMin, "Forward");
        t.AddCondition(AnimatorConditionMode.Less, r.fMax, "Forward");
        t.AddCondition(AnimatorConditionMode.Greater, r.sMin, "Side");
        t.AddCondition(AnimatorConditionMode.Less, r.sMax, "Side");
    }

    static Canvas MakeCanvas(out Text text)
    {
        var cgo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = cgo.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var sc = cgo.GetComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution = new Vector2(1080, 1920);
        var tgo = new GameObject("Texto", typeof(Text)); tgo.transform.SetParent(cgo.transform, false);
        text = tgo.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 36; text.color = Color.white; text.alignment = TextAnchor.UpperLeft;
        text.horizontalOverflow = HorizontalWrapMode.Wrap; text.verticalOverflow = VerticalWrapMode.Overflow;
        var rt = text.rectTransform; rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = new Vector2(30, 30); rt.offsetMax = new Vector2(-30, -30);
        return canvas;
    }

    static void BuildSensorsScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var cam = new GameObject("Main Camera", typeof(Camera)); cam.tag = "MainCamera";
        cam.GetComponent<Camera>().clearFlags = CameraClearFlags.SolidColor; cam.GetComponent<Camera>().backgroundColor = new Color(.08f, .1f, .15f);
        MakeCanvas(out var text);
        new GameObject("SensorsDisplay", typeof(SensorsDisplay)).GetComponent<SensorsDisplay>().output = text;
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Sensores.unity");
    }

    static void BuildCharacterScene(AnimatorController ctrl)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane); ground.name = "Suelo"; ground.transform.localScale = new Vector3(20, 1, 20);
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Footman/Prefabs/FootmanPBR.prefab");
        var ch = (GameObject)PrefabUtility.InstantiatePrefab(prefab); ch.name = "Personaje"; ch.transform.position = Vector3.zero;
        var an = ch.GetComponent<Animator>() ?? ch.AddComponent<Animator>(); an.runtimeAnimatorController = ctrl; an.applyRootMotion = false;
        ch.AddComponent<CharacterSensorController>();
        var cam = Camera.main; cam.transform.SetParent(ch.transform, false);
        cam.transform.localPosition = new Vector3(0, 3, -4.5f); cam.transform.localRotation = Quaternion.Euler(30, 0, 0);
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Personaje.unity");
    }
}
