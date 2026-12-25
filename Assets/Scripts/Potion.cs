using UnityEngine;

public class Potion : MonoBehaviour, IHealthEffects
{
   [SerializeField] private int healAmount = 10;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        Health health = other.GetComponent<Health>();
        if (health != null)
        {
            health.Receive(this);
            Destroy(gameObject);
        }
    }

    public void ApplyTo(Health target)
    {
        target.Heal(healAmount);
    }
}
