using UnityEngine;
using UnityEngine.SceneManagement;
public class MenuUI : MonoBehaviour {
    int bots; void Start() { bots = PlayerPrefs.GetInt("bots", 20); }
    void OnGUI() {
        float W = Screen.width, H = Screen.height; int fs = (int)(H / 14); var t = new GUIStyle(GUI.skin.label) { fontSize = fs * 2, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold }; t.normal.textColor = Color.white;
        GUI.skin.button.fontSize = fs; GUI.Label(new Rect(0, H * 0.05f, W, H * 0.25f), "BATTLE STRIKE 3D", t);
        if (GUI.Button(new Rect(W * 0.3f, H * 0.35f, W * 0.4f, H * 0.14f), "PLAY")) SceneManager.LoadScene("BattleArena");
        if (GUI.Button(new Rect(W * 0.3f, H * 0.52f, W * 0.1f, H * 0.14f), "-")) { bots = Mathf.Max(1, bots - 5); PlayerPrefs.SetInt("bots", bots); }
        GUI.Label(new Rect(W * 0.4f, H * 0.52f, W * 0.2f, H * 0.14f), "Bots: " + bots, t);
        if (GUI.Button(new Rect(W * 0.6f, H * 0.52f, W * 0.1f, H * 0.14f), "+")) { bots = Mathf.Min(50, bots + 5); PlayerPrefs.SetInt("bots", bots); }
        if (GUI.Button(new Rect(W * 0.3f, H * 0.69f, W * 0.4f, H * 0.14f), "EXIT")) Application.Quit();
    }
}
