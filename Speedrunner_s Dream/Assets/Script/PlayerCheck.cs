using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCheck : MonoBehaviour
{
    [SerializeField]
    GameObject enemy;
    [SerializeField]
    EnemyAttackManager enemyAttack;

    float attackCooldown;
    [SerializeField]
    float baseAttackCooldown;
    [SerializeField]
    float detectionRadius;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        attackCooldown -= Time.deltaTime;
        if (!enemyAttack.isAttacking && attackCooldown <= 0)
        {
            foreach (var collider in Physics2D.OverlapCircleAll(transform.position, detectionRadius))
            {
                if (collider.tag == "Player")
                {
                    attackCooldown = baseAttackCooldown;
                    enemyAttack.isAttacking = true;
                }
            }
        }


    }

}
