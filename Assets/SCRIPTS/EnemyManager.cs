using UnityEngine;
using System.Collections.Generic;

public class EnemyManager : MonoBehaviour
{
    [SerializeField] private float specialInterval = 8f;
    [SerializeField] private List<Enemy> enemies = new List<Enemy>();

    private float _nextSpecialTime;

    private void Start()
    {
        _nextSpecialTime = Time.time + specialInterval;
    }

    private void Update()
    {
        if (Time.time < _nextSpecialTime) return;
        _nextSpecialTime = Time.time + specialInterval;

        enemies.RemoveAll(enemy => enemy == null);  

        foreach (Enemy enemy in enemies)
        {
            enemy.SpecialMove();   
        }
    }
}
