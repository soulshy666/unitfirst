using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PhysicsCheckFO : PhysicsCheck
{

    //玩家检测
    [Header("玩家检测设置（圆形范围检测）")]
    
    public float range = 0.3f;                    //检测范围

    public Transform player;

    private void Awake()
    {
        player = GetComponent<Transform>();
    }



    private void Update()
    {
        FOCheckPlayer();
    }


    public bool FOCheckPlayer()
    {
        Vector2 scaledOffset = new Vector2(playerCheckOffset.x * transform.localScale.x,  playerCheckOffset.y * transform.localScale.y);
        Vector2 checkPos = (Vector2)transform.position + scaledOffset;
        // 获取检测到的碰撞体
        Collider2D detectedCollider = Physics2D.OverlapCircle(checkPos, range, playerLayer);

        if (detectedCollider != null)
        {
            if (Vector2.Distance((Vector2)gameObject.transform.position, (Vector2)player.transform.position) < range)
            {
                // 检测到物体时，判断Tag是否与自身相同
                if (detectedCollider.tag == gameObject.tag)
                {
                    IsDetectPlayer = false;
                    return false;
                }
                // Tag不同则视为有效检测
                IsDetectPlayer = true;
                return true;

            }

        }
        // 未检测到物体
        IsDetectPlayer = false;
        return false;
    }




    private void OnDrawGizmosSelected()
    {
        // 前方玩家检测范围（黄色）
        Gizmos.color = Color.yellow;
        Vector2 gizmoPlayerOffset = new Vector2(playerCheckOffset.x* transform.localScale.x, playerCheckOffset.y*transform.localScale.y);
        Gizmos.DrawWireSphere((Vector2)transform.position + gizmoPlayerOffset, range);
    }
}
