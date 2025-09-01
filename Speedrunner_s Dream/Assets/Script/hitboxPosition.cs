using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class hitboxPosition : MonoBehaviour
{
    [SerializeField]
    GameObject hbPosition;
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
        if(hbPosition != null)
        transform.position = hbPosition.transform.position;
        else
        {
            Destroy(gameObject);
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {

        if (collision.tag == "Player")
        {
                collision.gameObject.GetComponent<PlayerMovement>().Takedamage(damage);
        }

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.tag == "Player")
        {
            collision.gameObject.GetComponent<PlayerMovement>().Takedamage(damage);
        }

    }
}
