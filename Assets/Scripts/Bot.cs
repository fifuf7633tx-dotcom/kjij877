using UnityEngine;
using UnityEngine.AI;
public class Bot : MonoBehaviour {
    public enum S { Idle, Patrol, Chase, Attack, Reload, Retreat, Dead }
    public S state = S.Patrol; NavMeshAgent ag; Health hp, target; int ammo = 20; float nextShot, reloadEnd, think;
    void Start() {
        ag = GetComponent<NavMeshAgent>(); hp = GetComponent<Health>();
        ag.speed = Random.Range(3.5f, 5f); think = Random.value;
        hp.OnDeath += _ => { state = S.Dead; ag.enabled = false; transform.Rotate(90, 0, 0); GameManager.I.Changed(); };
    }
    void Update() {
        if (state == S.Dead || GameManager.I.state != GameManager.State.Playing) { if (ag && ag.enabled) ag.isStopped = true; return; }
        ag.isStopped = false;
        if (GameManager.I.Outside(transform.position)) { state = S.Retreat; ag.SetDestination(GameManager.I.center); return; }
        if (state == S.Reload) { ag.isStopped = true; if (Time.time >= reloadEnd) { ammo = 20; state = S.Patrol; } return; }
        if (Time.time > think) { think = Time.time + 0.4f; target = GameManager.I.Nearest(this, hp, 40f); }
        if (target != null && !target.dead) {
            float d = Vector3.Distance(transform.position, target.transform.position);
            bool see = Physics.Linecast(transform.position + Vector3.up, target.transform.position + Vector3.up, out var h) && h.collider.GetComponentInParent<Health>() == target;
            if (see && d < 20f) {
                state = S.Attack; ag.isStopped = true; Vector3 f = target.transform.position - transform.position; f.y = 0; transform.rotation = Quaternion.LookRotation(f);
                if (ammo <= 0) { state = S.Reload; reloadEnd = Time.time + 2f; return; }
                if (Time.time >= nextShot) { nextShot = Time.time + 0.6f; ammo--; if (Random.value < 0.3f) target.Damage(8); }
                return;
            }
            state = S.Chase; ag.SetDestination(target.transform.position); return;
        }
        state = S.Patrol;
        if (!ag.hasPath || ag.remainingDistance < 2f) {
            Vector3 p = transform.position + Random.insideUnitSphere * 40f;
            if (NavMesh.SamplePosition(p, out var nh, 20f, NavMesh.AllAreas)) ag.SetDestination(nh.position);
        }
    }
}
