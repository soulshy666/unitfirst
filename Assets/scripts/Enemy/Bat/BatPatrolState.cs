using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BatPatrolState : BaseState
{


    public override void OnEnter(Enemy enemy)
    {
        Debug.Log("òùòð´ý»ú×´Ì¬½øÈë");
        currentenemy = enemy;
        currentenemy.canMove = false;
        currentenemy.currentSpeed = 0;
        currentenemy.rb.velocity = Vector2.zero;
        currentenemy.stop = true;
        currentenemy.currentStopTime = currentenemy.stopTime;
    }
    public override void LogicUpdate()
    {
        if (currentenemy.physicsCheckFO.FOCheckPlayer())
        {
            Debug.Log("·¢ÏÖÍæ¼Ò£¬ÇÐ»»×·»÷×´Ì¬");
            currentenemy.SwitchState(NPCState.Chase);
        }

        if (currentenemy.physicsCheck.IntAttack())
        {
            currentenemy.SwitchState(NPCState.Attack);
        }
    }


    public override void PhysicsUpdate()
    {
    }
    public override void OnExit()
    {

        currentenemy.lostTimeCounter = currentenemy.lostTime;
        currentenemy.stop = false;
    }
}
