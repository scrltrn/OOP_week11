using System;
using UnityEngine;
public class Health : MonoBehaviour
{
   [SerializeField] readonly int maxHealth = 100;
   private int _currentHealth;
   private int _minValue = 0;
    
    public event Action OnDeath;

    public int CurrentHealth
    {
        get 
        {
            return _currentHealth;
        }
        private set
        {
            _currentHealth = Mathf.Clamp(value, _minValue, maxHealth);
        }
        
    }

    public bool IsAlive
    {
        get {return CurrentHealth > _minValue;}
    }
  
   void Start()
    {
        CurrentHealth = maxHealth;
    }
    public void TakenDamage(int damage)
    {
        if(!IsAlive)
        {
            return;
        }
       CurrentHealth -= damage;
       
        Debug.Log($"uve taken dmg son: {CurrentHealth}");

        if(!IsAlive)
        {
            Dead();
        }
    }

    public void Heal(int healAmount)
    {
        if(!IsAlive) return;

        CurrentHealth += healAmount;
        Debug.Log($"{CurrentHealth}");
    }
    void Dead()
    {
        OnDeath?.Invoke();
        Debug.Log("dumdumdum");
    }

    internal static void Heal()
    {
        throw new NotImplementedException();
    }
}
