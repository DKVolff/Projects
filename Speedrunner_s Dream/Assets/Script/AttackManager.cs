using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackManager : MonoBehaviour
{
    [SerializeField]
    float attackDuration = 0.2f;
    [SerializeField]
    GameObject boxProjectile;
    [SerializeField]
    int damage;
    // Start is called before the first frame update
    void Start()
    {
        damage += GetComponentInParent<PlayerMovement>().damage;
    }

    // Update is called once per frame
    void Update()
    {
        attackDuration -= Time.deltaTime;
        if (attackDuration <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.tag == "Enemy")
        {
            collision.gameObject.GetComponent<EnemyMovement>().Takedamage(damage);
        }

    }


}
