using System.IO;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class SceneGenerator {
    static Material Mat(string n, Color c) {
        string p = "Assets/Materials/" + n + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p); if (m) return m;
        m = new Material(Shader.Find("Standard")) { color = c }; AssetDatabase.CreateAsset(m, p); return m;
    }
    static GameObject Prim(PrimitiveType t, string n, Vector3 pos, Vector3 sc, Material m, Transform parent) {
        var g = GameObject.CreatePrimitive(t); g.name = n; g.transform.SetParent(parent); g.transform.position = pos; g.transform.localScale = sc; g.GetComponent<Renderer>().sharedMaterial = m; return g;
    }
    [MenuItem("BattleStrike/Generate All")]
    public static void GenerateAll() {
        Directory.CreateDirectory("Assets/Scenes"); Directory.CreateDirectory("Assets/Materials");
        var menu = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var cam = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)); cam.tag = "MainCamera"; cam.GetComponent<Camera>().backgroundColor = new Color(0.05f, 0.07f, 0.05f); cam.GetComponent<Camera>().clearFlags = CameraClearFlags.SolidColor;
        new GameObject("Menu", typeof(MenuUI)); EditorSceneManager.SaveScene(menu, "Assets/Scenes/MainMenu.unity");
        var sc = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var l = new GameObject("Sun", typeof(Light)); l.GetComponent<Light>().type = LightType.Directional; l.transform.rotation = Quaternion.Euler(50, -30, 0); l.GetComponent<Light>().shadows = LightShadows.Soft;
        var world = new GameObject("World"); var grass = Mat("Grass", new Color(0.25f, 0.45f, 0.2f)); var conc = Mat("Concrete", new Color(0.55f, 0.55f, 0.55f)); var wood = Mat("Wood", new Color(0.4f, 0.28f, 0.15f)); var leaf = Mat("Leaf", new Color(0.1f, 0.35f, 0.1f)); var water = Mat("Water", new Color(0.1f, 0.3f, 0.7f));
        Prim(PrimitiveType.Plane, "Ground", Vector3.zero, new Vector3(40, 1, 40), grass, world.transform);
        Random.InitState(7);
        string[] zones = { "MilitaryBase", "Village", "Industrial", "Factory", "Warehouse", "WatchTower" };
        for (int z = 0; z < zones.Length; z++) {
            float a = z / (float)zones.Length * Mathf.PI * 2; Vector3 c = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * 90;
            var zp = new GameObject(zones[z]).transform; zp.SetParent(world.transform);
            for (int i = 0; i < 6; i++) Prim(PrimitiveType.Cube, "Building", c + new Vector3(Random.Range(-25f, 25f), 3, Random.Range(-25f, 25f)), new Vector3(Random.Range(6f, 12f), Random.Range(4f, 8f), Random.Range(6f, 12f)), conc, zp);
            if (z == 5) Prim(PrimitiveType.Cylinder, "Tower", c + new Vector3(0, 10, 0), new Vector3(4, 10, 4), wood, zp);
        }
        for (int i = 0; i < 120; i++) { Vector3 p = new Vector3(Random.Range(-180f, 180f), 0, Random.Range(-180f, 180f)); if (p.magnitude < 20) continue; Prim(PrimitiveType.Cylinder, "Trunk", p + Vector3.up * 2, new Vector3(0.6f, 2, 0.6f), wood, world.transform); Prim(PrimitiveType.Sphere, "Leaves", p + Vector3.up * 5, Vector3.one * 4, leaf, world.transform); }
        for (int i = 0; i < 40; i++) Prim(PrimitiveType.Cube, "Cover", new Vector3(Random.Range(-150f, 150f), 0.75f, Random.Range(-150f, 150f)), new Vector3(2, 1.5f, 1), conc, world.transform);
        Prim(PrimitiveType.Cube, "River", new Vector3(0, 0.02f, -60), new Vector3(400, 0.05f, 8), water, world.transform);
        var surf = world.AddComponent<NavMeshSurface>();
        var mc = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)); mc.tag = "MainCamera"; mc.transform.position = new Vector3(0, 4, -6);
        var pl = GameObject.CreatePrimitive(PrimitiveType.Capsule); pl.name = "Player"; pl.transform.position = new Vector3(0, 1.1f, 0); Object.DestroyImmediate(pl.GetComponent<CapsuleCollider>()); pl.GetComponent<Renderer>().sharedMaterial = Mat("Player", new Color(0.8f, 0.6f, 0.1f));
        var cc = pl.AddComponent<CharacterController>(); cc.height = 2; cc.radius = 0.5f; pl.AddComponent<Health>(); var pc = pl.AddComponent<PlayerController>();
        var gm = new GameObject("GameManager").AddComponent<GameManager>(); gm.surface = surf; gm.player = pc; gm.zoneMat = Mat("Zone", Color.red);
        EditorSceneManager.SaveScene(sc, "Assets/Scenes/BattleArena.unity");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true), new EditorBuildSettingsScene("Assets/Scenes/BattleArena.unity", true) };
        var nb = NamedBuildTarget.Android;
        PlayerSettings.companyName = "rahul"; PlayerSettings.productName = "Battle Strike 3D"; PlayerSettings.SetApplicationIdentifier(nb, "com.rahul.battlestrike");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft; PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.SetScriptingBackend(nb, ScriptingImplementation.IL2CPP); PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        EditorUserBuildSettings.buildAppBundle = false; AssetDatabase.SaveAssets();
    }
}
public static class BuildScript {
    public static void Build() {
        SceneGenerator.GenerateAll();
        string path = "build/Android/BattleStrike3D.apk"; var a = System.Environment.GetCommandLineArgs();
        for (int i = 0; i < a.Length - 1; i++) if (a[i] == "-customBuildPath") path = a[i + 1];
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { "Assets/Scenes/MainMenu.unity", "Assets/Scenes/BattleArena.unity" }, locationPathName = path, target = BuildTarget.Android, options = BuildOptions.None });
        if (r.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) EditorApplication.Exit(1);
    }
}
