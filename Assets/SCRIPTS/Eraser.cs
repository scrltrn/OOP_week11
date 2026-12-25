using UnityEngine;

public class Eraser : Enemy
{
   [SerializeField] private int selfHealAmount = 10;

    public override void ApplyTo(Health target)
    {
        base.ApplyTo(target); 
        target.TakenDamage(2);
        Debug.Log($"{enemyName} smudges you!");
    }

    public override void SpecialMove()
    {
        _health.Heal(selfHealAmount);
        Debug.Log($"{enemyName} rubs itself clean!");
    }

}

