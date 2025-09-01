using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttackManager : MonoBehaviour
{


    [SerializeField]
    Animator anim;
    public bool isAttacking;
    [SerializeField]
    TrailRenderer trail;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (isAttacking)
        {
            trail.emitting = true;
            anim.SetTrigger("Attacking");

        }
    }

    public void AttackEnd()
    {
        isAttacking = !isAttacking;
        trail.emitting = false;
        anim.ResetTrigger("Attacking");

    }
}
