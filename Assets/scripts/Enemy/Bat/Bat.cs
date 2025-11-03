using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bat : Enemy
{
    public override void Move()
    {
        base.Move();
    }
    protected override void Awake()
    {
        base.Awake();
        patrolState = new BatPatrolState();
        chaseState = new BatChaseState();
       
    }
}
