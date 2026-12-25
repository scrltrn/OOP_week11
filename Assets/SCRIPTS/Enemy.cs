using UnityEngine;

public abstract class Enemy : MonoBehaviour, IHealthEffects
{
    [SerializeField] protected string enemyName = "Intimidating Eraser";
    [SerializeField] protected int damage = 10;
    [SerializeField] protected float damageCooldown = 1f;
    [SerializeField] protected float moveSpeed = 2f;  

    protected EnemyType _data;
    private Rigidbody _rb;
    protected Health _health;
    private Transform _player;
    private float _nextDamageTime;

    protected virtual void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.freezeRotation = true;

        _health = GetComponent<Health>();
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
            playerHealth.Receive(this);
        }
    }

    public virtual void ApplyTo(Health target)
    {
        target.TakenDamage(_data.Attack);
    }
    public abstract void SpecialMove();
}