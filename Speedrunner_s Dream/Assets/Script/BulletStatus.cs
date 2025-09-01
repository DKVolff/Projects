using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BulletStatus : MonoBehaviour
{
    [SerializeField]
    GameObject explodePrefab;
    [SerializeField]
    int damage;
    // Start is called before the first frame update
    void Start()
    {
        damage += (int)(GameObject.Find("Player").GetComponent<PlayerMovement>().roomsCleared / (22 - (GameObject.Find("Player").GetComponent<PlayerMovement>().difficulty * 2)));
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
        }
        if (collision.tag != "Hitbox")
        {
            var explosion = Instantiate(explodePrefab, gameObject.transform.position, Quaternion.identity, null);
            Destroy(gameObject);
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {

        if (collision.tag != "Hitbox")
        {
            var explosion = Instantiate(explodePrefab, gameObject.transform.position, Quaternion.identity, null);
            Destroy(gameObject);
        }

    }
}
