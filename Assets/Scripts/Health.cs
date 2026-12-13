using UnityEngine;
public class Health : MonoBehaviour {
    public float max = 100, hp; public bool dead; public System.Action<Health> OnDeath;
    void Awake() { hp = max; }
    public void Damage(float d) { if (dead) return; hp -= d; if (hp <= 0) { hp = 0; dead = true; OnDeath?.Invoke(this); } }
}
