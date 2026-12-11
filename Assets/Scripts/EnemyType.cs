using UnityEngine;

public class EnemyType
{
   private string _enemyName;
    private int _enemyAttackAmount;
    private int _enemyHealth;


    public string Name
    {
        get {return _enemyName;}
    }

    public int Attack
    {
        get {return _enemyAttackAmount;}
    }

    public int EnemyHealth
    {
        get {return _enemyHealth;}
    }
    public EnemyType(string name, int damage, int health)
    {
        _enemyName = name;
        _enemyAttackAmount = damage;
        _enemyHealth = health;
    }
}
