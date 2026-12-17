using UnityEngine;

public class Eraser : Enemy
{
    protected override void AttackPlayer(Health playerHealth)
    {
        base.AttackPlayer(playerHealth);    
        
        playerHealth.TakenDamage(2);      
        Debug.Log($"{enemyName} dmged u!");
    }

    

}

