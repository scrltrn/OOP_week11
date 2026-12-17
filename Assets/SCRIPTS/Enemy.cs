using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] protected string enemyName = "Intimidating Eraser";
    [SerializeField] protected int damage = 10;
    [SerializeField] protected float damageCooldown = 1f;
    [SerializeField] private float moveSpeed = 2f;  

    protected EnemyType _data;
    private Rigidbody _rb;
    private Health _health;
    private Transform _player;
    private float _nextDamageTime;

    protected virtual void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.freezeRotation = true;

        _health = GetComponent<Health>();
        _health.OnDeath += Die;
    }

    private void OnDestroy()
    {
        if (_health != null) _health.OnDeath -= Die;
    }

    protected virtual void Start()
    {
        _data = new EnemyType(enemyName, damage);

        CharController playerController = FindAnyObjectByType<CharController>();
        if (playerController != null) _player = playerController.transform;
    }

    protected virtual void Die()
    {
        Destroy(gameObject);
    }
    private void FixedUpdate()
    {
        FollowPlayer();
    }

    private void FollowPlayer()
    {
        if (_player == null) return;

        Vector3 direction = _player.position - transform.position;
        direction.y = 0f;
        direction.Normalize();

        _rb.MovePosition(_rb.position + direction * moveSpeed * Time.fixedDeltaTime);
    }

    private void OnCollisionStay(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;
        if (Time.time < _nextDamageTime) return;

        Health playerHealth = collision.gameObject.GetComponent<Health>();
        if (playerHealth != null)
        {
            _nextDamageTime = Time.time + damageCooldown;
            AttackPlayer(playerHealth);
        }
    }

    protected virtual void AttackPlayer(Health playerHealth)
    {
        playerHealth.TakenDamage(_data.Attack);
    }
}