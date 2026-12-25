using UnityEngine;

public class Sharpener : Enemy, IHealthEffects
{
   [SerializeField] private int attackGrowth = 2;

    public override void ApplyTo(Health target)
    {
        base.ApplyTo(target);
        Debug.Log($"{enemyName} shaves you!");
    }

    public override void SpecialMove()
    {
        _data.IncreaseAttack(attackGrowth);   
        Debug.Log($"{enemyName} sharpens itself! Attack: {_data.Attack}");
    }
   
}
