using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BatChaseState : BaseState
{
    

    public override void OnEnter(Enemy enemy)
    {
        Debug.Log("蝙蝠追击状态");
        currentenemy = enemy;
        currentenemy.canMove = true;
        currentenemy.currentSpeed = currentenemy.chaseSpeed;
    }
    public override void LogicUpdate()
    {
        currentenemy.currentStopTime = 0;

        //失去玩家后，延迟0.5秒再切巡逻（避免检测抖动）
        if (!currentenemy.physicsCheckFO.IsDetectPlayer)
        {
           
            if (currentenemy.lostTimeCounter <= 0)
            {
                currentenemy.SwitchState(NPCState.Patrol);
                
            }
        }
        

        

        if (Player.instance.gameObject.layer == 8)
        {
            currentenemy.SwitchState(NPCState.Patrol);
        }
    }






    public override void PhysicsUpdate()
    {
        // 获取当前敌人的PhysicsCheck组件（确保敌人对象上已挂载该组件）
        PhysicsCheck physicsCheck = currentenemy.GetComponent<PhysicsCheck>();
        if (physicsCheck == null)
        {
            Debug.LogError("敌人未挂载PhysicsCheck组件，无法获取intAttackOffset偏移量！");
            return;
        }

        // 计算适配朝向的攻击偏移量（与PhysicsCheck中偏移量处理逻辑保持一致）
        Vector2 scaledIntAttackOffset = new Vector2(
            physicsCheck.intAttackOffset.x * currentenemy.transform.localScale.x,
            physicsCheck.intAttackOffset.y
        );

        // 计算攻击范围参考位置（敌人位置 + 适配后的偏移量）
        Vector2 attackReferencePos = (Vector2)currentenemy.transform.position + scaledIntAttackOffset;

        // 基于参考位置判断玩家方位，设置敌人朝向（保留原地面检测条件）
        // BatChaseState.cs 中 PhysicsUpdate() 部分（删除所有 Isground 判断）
        if ((currentenemy.shell != null && !currentenemy.shell.activeSelf) || currentenemy.shell == null)
        {
            // 去掉：&& Player.instance.physicsCheck.Isground
            if (Player.instance.transform.position.x <= attackReferencePos.x)
            {
                currentenemy.transform.localScale = new Vector2(1, 1);
            }
            else if (Player.instance.transform.position.x > attackReferencePos.x)
            {
                currentenemy.transform.localScale = new Vector2(-1, 1);
            }
        }
        else if (currentenemy.shell != null && currentenemy.shell.activeSelf)
        {
            // 去掉：&& Player.instance.physicsCheck.Isground
            if (currentenemy.shell.transform.position.x <= attackReferencePos.x)
            {
                currentenemy.transform.localScale = new Vector2(1, 1);
            }
            else if (currentenemy.shell.transform.position.x > attackReferencePos.x)
            {
                currentenemy.transform.localScale = new Vector2(-1, 1);
            }
        }
       

        if (currentenemy.physicsCheckFO.IsDetectPlayer)
        {
            if (currentenemy.canMove && !currentenemy.isHurt && !currentenemy.isDeath)
            {
                //增加y轴误差容忍
                
                float yTolerance = 1f;
                if (Player.instance.transform.position.y + currentenemy.playerHeadOffset.y < currentenemy.transform.position.y - yTolerance)
                {
                    currentenemy.yDir.y = -1; //向下的朝向
                    currentenemy.YMove();
                }
                else if (Player.instance.transform.position.y  + currentenemy.playerHeadOffset.y > currentenemy.transform.position.y + yTolerance)
                {
                    currentenemy.yDir.y = 1; //向上的朝向
                    currentenemy.YMove();
                }
                else if(Player.instance.transform.position.y + currentenemy.playerHeadOffset.y == currentenemy.transform.position.y)
                {
                    //同一y轴时，执行水平移动（朝玩家x方向）
                    currentenemy.Move();
                }
            }
        }
    }
    public override void OnExit()
    {
        Debug.Log("退出追击模式");
    }
}

