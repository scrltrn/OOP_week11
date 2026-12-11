using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private string enemyName = "Intimidating Eraser";
    [SerializeField] private int damage = 10;
    [SerializeField] private float damageCooldown = 1f;
    [SerializeField] private int enemyHealth = 100;

    private EnemyType _eraser;
    private float _nextDamageTime;

    void Start()
    {
        _eraser = new EnemyType(enemyName, damage,enemyHealth);  
    }

    private void OnCollisionStay(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;
        if (Time.time < _nextDamageTime) return;

        Health playerHealth = collision.gameObject.GetComponent<Health>();
        if (playerHealth != null)
        {
            _nextDamageTime = Time.time + damageCooldown;
            playerHealth.TakenDamage(_eraser.Attack);
        }
    }
}