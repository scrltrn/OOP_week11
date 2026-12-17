using UnityEngine;

public class Potion : MonoBehaviour
{
    private GameObject player;
    private CapsuleCollider _col;
    [SerializeField] private int healAmount = 10;

    private Health health;

    void Start()
    {
        _col = GetComponent<CapsuleCollider>();
    }

    void OnTriggerEnter(Collider other)
    { 
        if(!other.GetComponent<Health>())
        {
            return;
        }
       
        Health health = player.GetComponent<Health>();
      
       if(health != null)
        {
            health.Heal(healAmount);
            Debug.Log("Picked up:" + other.gameObject.name);
            Destroy(gameObject);
        }
    }
}
