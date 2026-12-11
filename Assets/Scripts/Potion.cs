using UnityEngine;

public class Potion : MonoBehaviour
{
    private GameObject player;
    [SerializeField] private int healAmount = 10;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }
    void OnTriggerEnter(Collider other)
    { 
        if(!other.CompareTag("Player"))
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
