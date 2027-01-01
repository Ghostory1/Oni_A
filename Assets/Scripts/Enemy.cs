using UnityEngine;

public class Enemy : Entity
{
    public Enemy_IdleState idleState;
    public Enemy_MoveState moveState;
    public Enemy_AttackState attackState;

    [Header("Movement details")]
    public float idleTime = 2.0f;
    public float moveSpeed = 1.4f;

    [Range(0.0f, 2.0f)]
    public float moveAnimSpeedMultiflier = 1.0f;
}
