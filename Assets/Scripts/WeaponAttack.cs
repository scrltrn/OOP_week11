using UnityEngine;

public class WeaponAttack : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private LayerMask enemyLayer;

    [SerializeField] private string swordName = "Cardboard Sword";
    [SerializeField] private int swordDamage = 25;
    [SerializeField] private float swordRange = 1.5f;
    [SerializeField] private float swordCooldown = 0.5f;
    [SerializeField] private float swordRadius = 0.75f;

    private Weapon _sword;
    private float _nextAttackTime;

   void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }


    private void Start()
    {
        _sword = new Weapon(swordName, swordDamage);  
    }

    public void Attack()
    {
        if (Time.time < _nextAttackTime) return;
        _nextAttackTime = Time.time + swordCooldown;

        SwordAttack();
    }

   
    private void SwordAttack()
    {
        if (animator != null) animator.SetTrigger("Attack");

        Vector3 center = transform.position + transform.forward * (swordRange * 0.5f);
        Collider[] hits = Physics.OverlapSphere(center, swordRange, enemyLayer);
        Debug.Log($"Sword swing: found {hits.Length} colliders");

        foreach (Collider hit in hits)
        {
            Health health = hit.GetComponentInParent<Health>();
            if (health == null)
            {
                Debug.Log($"{hit.name} has no Health component");
                continue;
            }
            health.TakenDamage(_sword.Attack);
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + transform.forward * swordRange, swordRadius);
    }
}