using UnityEngine;

public class Pencil : Enemy
{
    protected override void AttackPlayer(Health playerHealth)
    {
        playerHealth.TakenDamage(_data.Attack * 2);  
        Debug.Log($"{enemyName} pierces you!");
    }
}
