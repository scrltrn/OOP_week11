using UnityEngine;

public class EnemyType
{
   private string _enemyName;
    private int _enemyAttackAmount;

    public string Name
    {
        get {return _enemyName;}
    }

    public int Attack
    {
        get {return _enemyAttackAmount;}
        private set { _enemyAttackAmount = Mathf.Max(0, value); } 
    }

    public EnemyType(string name, int damage)
    {
        _enemyName = name;
        _enemyAttackAmount = damage;
    }
    public void IncreaseAttack (int amount)
    {
        Attack += amount;
    }
}
