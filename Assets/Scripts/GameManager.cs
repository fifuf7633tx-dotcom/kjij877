using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour {
    public enum State { Countdown, Playing, Won, Lost }
    public static GameManager I; public State state = State.Countdown; public NavMeshSurface surface; public PlayerController player; public Material zoneMat;
    public Vector3 center = Vector3.zero; public float zoneStart = 150, zoneEnd = 12, shrinkTime = 240, radius; float t0, countdown = 5, matchTime; int alive; LineRenderer ring;
    public List<Health> all = new List<Health>();
    void Awake() { I = this; Time.timeScale = 1; }
    void Start() {
        surface.BuildNavMesh(); radius = zoneStart; all.Add(player.GetComponent<Health>());
        int n = PlayerPrefs.GetInt("bots", 20);
        for (int i = 0; i < n; i++) {
            Vector3 p = new Vector3(Random.Range(-120f, 120f), 1, Random.Range(-120f, 120f));
            if (!NavMesh.SamplePosition(p, out var h, 30f, NavMesh.AllAreas) || Vector3.Distance(h.position, Vector3.zero) < 15) { i--; continue; }
            var b = GameObject.CreatePrimitive(PrimitiveType.Capsule); b.name = "Bot" + i; b.transform.position = h.position;
            b.GetComponent<Renderer>().material.color = Color.HSVToRGB(Random.value, 0.6f, 0.8f);
            var ag = b.AddComponent<NavMeshAgent>(); ag.height = 2; ag.radius = 0.5f; b.AddComponent<Health>(); b.AddComponent<Bot>(); all.Add(b.GetComponent<Health>());
        }
        var go = new GameObject("Zone"); ring = go.AddComponent<LineRenderer>(); ring.loop = true; ring.positionCount = 64; ring.widthMultiplier = 1f; if (zoneMat) ring.material = zoneMat;
        Changed();
    }
    public void Changed() { alive = all.FindAll(x => !x.dead).Count; if (state == State.Playing && alive <= 1 && !player.health.dead) state = State.Won; }
    public void PlayerDied() { state = State.Lost; }
    public bool Outside(Vector3 p) { Vector3 d = p - center; d.y = 0; return d.magnitude > radius; }
    public Health Nearest(Bot self, Health me, float max) {
        Health best = null; float bd = max;
        foreach (var h in all) { if (h == me || h.dead) continue; float d = Vector3.Distance(h.transform.position, self.transform.position); if (d < bd) { bd = d; best = h; } }
        return best;
    }
    void Update() {
        if (state == State.Countdown) { countdown -= Time.deltaTime; if (countdown <= 0) { state = State.Playing; t0 = Time.time; } }
        if (state == State.Playing) {
            matchTime = Time.time - t0; radius = Mathf.Lerp(zoneStart, zoneEnd, Mathf.Clamp01((matchTime - 20f) / shrinkTime));
            foreach (var h in all) if (!h.dead && Outside(h.transform.position)) h.Damage(3f * Time.deltaTime);
            Changed();
        }
        for (int i = 0; i < 64; i++) { float a = i / 64f * Mathf.PI * 2; ring.SetPosition(i, center + new Vector3(Mathf.Cos(a), 0.5f, Mathf.Sin(a)) * radius); }
    }
    void OnGUI() {
        int fs = Screen.height / 28; var st = new GUIStyle(GUI.skin.label) { fontSize = fs, fontStyle = FontStyle.Bold }; st.normal.textColor = Color.white;
        var hp = player.health; GUI.Label(new Rect(20, 10, 700, fs * 2), "HP " + Mathf.CeilToInt(hp.hp) + "   Ammo " + player.mag + "/" + player.reserve + (player.reloading ? " (reloading)" : ""), st);
        GUI.Label(new Rect(20, 10 + fs * 1.5f, 700, fs * 2), "Alive " + alive + "   Kills " + player.kills + "   Zone " + Mathf.RoundToInt(radius) + "m" + (state == State.Countdown ? "   Starts in " + Mathf.CeilToInt(countdown) : ""), st);
        string[] names = { "FIRE", "JUMP", "RELOAD", "SPRINT" }; var rs = player.Buttons();
        for (int i = 0; i < rs.Length; i++) GUI.Box(new Rect(rs[i].x, Screen.height - rs[i].yMax, rs[i].width, rs[i].height), names[i]);
        if (state == State.Won || state == State.Lost) {
            float w = Screen.width * 0.5f, h = Screen.height * 0.6f; var r = new Rect((Screen.width - w) / 2, (Screen.height - h) / 2, w, h); GUI.Box(r, "");
            GUI.Label(new Rect(r.x + 20, r.y + 10, w, fs * 3), (state == State.Won ? "VICTORY" : "DEFEAT") + "\nKills: " + player.kills + "   Time: " + Mathf.RoundToInt(matchTime) + "s", st);
            if (GUI.Button(new Rect(r.x + 20, r.y + h * 0.5f, w - 40, h * 0.18f), "Play Again")) SceneManager.LoadScene("BattleArena");
            if (GUI.Button(new Rect(r.x + 20, r.y + h * 0.74f, w - 40, h * 0.18f), "Main Menu")) SceneManager.LoadScene("MainMenu");
        }
    }
}
