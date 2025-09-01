using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HarmfulEnviroment : MonoBehaviour
{
    [SerializeField]
    int damage;
    // Start is called before the first frame update
    void Start()
    {
        damage = 1 + (int)(GameObject.Find("Player").GetComponent<PlayerMovement>().roomsCleared / (22 - (GameObject.Find("Player").GetComponent<PlayerMovement>().difficulty * 2)));
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            collision.gameObject.GetComponent<PlayerMovement>().Takedamage(damage);
            //collision.gameObject.GetComponent<PlayerMovement>().RechargeJumps();

        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            collision.gameObject.GetComponent<PlayerMovement>().Takedamage(damage);
            //collision.gameObject.GetComponent<PlayerMovement>().RechargeJumps();

        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            collision.gameObject.GetComponent<PlayerMovement>().Takedamage(damage);
            //collision.gameObject.GetComponent<PlayerMovement>().RechargeJumps();

        }
    }


}
