using UnityEngine;
using UnityEngine.Events;

public class Fighter : MonoBehaviour
{
    [Header("Статы")]
    public int maxHealth = 100;
    [SerializeField] private int currentHealth;

    [Header("Атака")]
    public int baseDamage = 20;
    public int chipOnBlock = 5;
    public float attackCooldown = 0.7f;
    public float attackRange = 1.6f;
    public Transform attackPoint; // пустой child перед бойцом

    [Header("События")]
    public UnityEvent onDeath;

    // Рантайм
    private bool dead;
    private bool blocking;
    private float attackTimer;

    // Статистика боя
    public int DamageDealt { get; private set; }
    public int DamageTaken { get; private set; }

    void Awake() => currentHealth = maxHealth;

    void Update()
    {
        if (attackTimer > 0f) attackTimer -= Time.deltaTime;
    }

    public bool IsDead() => dead;
    public int CurrentHP() => currentHealth;
    public void SetBlocking(bool v) { if (!dead) blocking = v; }
    public bool IsBlocking() => blocking;

    public bool TryAttack(Fighter target)
    {
        if (dead || attackTimer > 0f || target == null || target.dead) return false;
        attackTimer = attackCooldown;

        // простая OverlapSphere от attackPoint
        Vector3 center = attackPoint != null ? attackPoint.position : transform.position + transform.forward * 0.9f;
        Collider[] cols = Physics.OverlapSphere(center, attackRange);
        foreach (var c in cols)
        {
            Fighter f = c.GetComponentInParent<Fighter>();
            if (f == target)
            {
                int dmg = f.blocking ? chipOnBlock : baseDamage;
                f.TakeDamage(dmg);
                DamageDealt += dmg;
                f.DamageTaken += dmg;
                return true;
            }
        }
        return false;
    }

    public void TakeDamage(int amount)
    {
        if (dead) return;
        currentHealth = Mathf.Max(0, currentHealth - Mathf.Max(0, amount));
        if (currentHealth <= 0) Die();
    }

    private void Die()
    {
        if (dead) return;
        dead = true;
        blocking = false;
        onDeath?.Invoke();
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, attackRange);
        }
    }
}
