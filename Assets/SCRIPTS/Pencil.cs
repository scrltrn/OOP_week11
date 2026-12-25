using UnityEngine;

public class Pencil : Enemy
{
    [SerializeField] private float speedBoost = 0.5f;
    [SerializeField] private float maxSpeed = 4f;

    public override void ApplyTo(Health target)
    {
        target.TakenDamage(_data.Attack * 2);  
        Debug.Log($"{enemyName} stabs you!");
    }

    public override void SpecialMove()
    {
        moveSpeed = Mathf.Min(moveSpeed + speedBoost, maxSpeed);
        Debug.Log($"{enemyName} scribbles faster! Speed: {moveSpeed}");
    }
}
