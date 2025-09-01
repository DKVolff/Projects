using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovementChecks : MonoBehaviour
{
    [SerializeField]
    GameObject enemy;
    //Aqui eu marco se o inimigo isflipped ou não, eu fico no FrontCheck dos inimigos
    public bool isFlipped;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.tag == "Terrain" || collision.tag == "PickupBlock" || collision.tag == "EnemyTurnAround")
        {
            if (!isFlipped)
            {

                enemy.transform.rotation = new Quaternion(0, 180, 0, 0);
                isFlipped = true;
            }
            else
            {
                enemy.transform.rotation = new Quaternion(0, 0, 0, 0);
                isFlipped = false;
            }
            enemy.GetComponent<EnemyMovement>().moveSpeed *= -1;
        }

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Terrain" || collision.tag == "PickupBlock" || collision.tag == "EnemyTurnAround")
        {
            if (!isFlipped)
            {

                enemy.transform.rotation = new Quaternion(0, 180, 0, 0);
                isFlipped = true;
            }
            else
            {
                enemy.transform.rotation = new Quaternion(0, 0, 0, 0);
                isFlipped = false;
            }
            enemy.GetComponent<EnemyMovement>().moveSpeed *= -1;
        }
    }
}

