using System;
using UnityEngine;

public class Weapon
{
    private string _name;
    private int _attackDamage;

    public string Name
    {
        get {return _name;}
    }

    public int Attack
    {
        get {return _attackDamage;}
        private set{_attackDamage = Mathf.Max(0, value);}
    }

    public Weapon(string name, int damage)
    {
        _name = name;
        _attackDamage = damage;
    }
}
