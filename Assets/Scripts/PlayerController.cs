using UnityEngine;
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour {
    public Health health; public int mag = 30, reserve = 120, kills; public bool reloading;
    CharacterController cc; Camera cam; float yaw, pitch = 15, vy, nextFire, reloadEnd;
    int moveId = -1, lookId = -1; Vector2 moveStart; bool sprinting;
    Rect fireR, jumpR, relR, sprR;
    void Start() {
        cc = GetComponent<CharacterController>(); health = GetComponent<Health>(); cam = Camera.main;
        float w = Screen.width, h = Screen.height, s = h * 0.18f;
        fireR = new Rect(w - s * 1.4f, s * 0.4f, s, s); jumpR = new Rect(w - s * 2.6f, s * 0.2f, s * 0.9f, s * 0.9f);
        relR = new Rect(w - s * 1.2f, s * 1.6f, s * 0.9f, s * 0.9f); sprR = new Rect(w - s * 2.6f, s * 1.4f, s * 0.9f, s * 0.9f);
        health.OnDeath += _ => GameManager.I.PlayerDied();
    }
    void Update() {
        if (health.dead || GameManager.I.state != GameManager.State.Playing) return;
        Vector2 mv = Vector2.zero, look = Vector2.zero; bool fire = false, jump = false, rel = false, spr = false;
        if (Input.touchCount > 0) {
            foreach (var t in Input.touches) {
                Vector2 p = t.position; bool end = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled;
                if (t.phase == TouchPhase.Began && !(fireR.Contains(p) || jumpR.Contains(p) || relR.Contains(p) || sprR.Contains(p))) {
                    if (p.x < Screen.width * 0.4f) { moveId = t.fingerId; moveStart = p; } else lookId = t.fingerId;
                }
                if (t.fingerId == moveId) { mv = Vector2.ClampMagnitude((p - moveStart) / (Screen.height * 0.12f), 1); if (end) moveId = -1; }
                else if (t.fingerId == lookId) { look += t.deltaPosition * 0.15f; if (end) lookId = -1; }
                else if (!end) {
                    if (fireR.Contains(p)) fire = true; if (sprR.Contains(p)) spr = true;
                    if (t.phase == TouchPhase.Began) { if (jumpR.Contains(p)) jump = true; if (relR.Contains(p)) rel = true; }
                }
            }
        } else {
            mv = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical")); look = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * 3;
            fire = Input.GetMouseButton(0); jump = Input.GetKeyDown(KeyCode.Space); rel = Input.GetKeyDown(KeyCode.R); spr = Input.GetKey(KeyCode.LeftShift);
        }
        sprinting = spr; yaw += look.x; pitch = Mathf.Clamp(pitch - look.y, -20, 60);
        transform.rotation = Quaternion.Euler(0, yaw, 0);
        Vector3 dir = transform.TransformDirection(new Vector3(mv.x, 0, mv.y)) * (spr ? 9f : 5.5f);
        if (cc.isGrounded) { vy = -1; if (jump) vy = 6.5f; } else vy -= 18f * Time.deltaTime;
        cc.Move((dir + Vector3.up * vy) * Time.deltaTime);
        if (rel && !reloading && mag < 30 && reserve > 0) { reloading = true; reloadEnd = Time.time + 1.6f; }
        if (reloading && Time.time >= reloadEnd) { int n = Mathf.Min(30 - mag, reserve); mag += n; reserve -= n; reloading = false; }
        if (fire && !reloading && Time.time >= nextFire) {
            if (mag <= 0) { if (reserve > 0) { reloading = true; reloadEnd = Time.time + 1.6f; } }
            else { nextFire = Time.time + 0.12f; mag--; Shoot(); }
        }
    }
    void Shoot() {
        Vector3 d = cam.transform.forward + Random.insideUnitSphere * 0.02f;
        if (Physics.Raycast(cam.transform.position, d, out var hit, 150f)) {
            var h = hit.collider.GetComponentInParent<Health>();
            if (h != null && h != health) { bool was = h.dead; h.Damage(25); if (!was && h.dead) kills++; }
        }
    }
    void LateUpdate() {
        if (cam == null) return;
        Vector3 head = transform.position + Vector3.up * 1.6f;
        Vector3 want = head + Quaternion.Euler(pitch, yaw, 0) * new Vector3(0.6f, 0.4f, -4f);
        if (Physics.Linecast(head, want, out var hit) && hit.collider.GetComponentInParent<Health>() == null) want = hit.point + (head - want).normalized * 0.2f;
        cam.transform.position = Vector3.Lerp(cam.transform.position, want, 0.5f);
        cam.transform.rotation = Quaternion.Euler(pitch, yaw, 0);
    }
    public Rect[] Buttons() { return new[] { fireR, jumpR, relR, sprR }; }
}
