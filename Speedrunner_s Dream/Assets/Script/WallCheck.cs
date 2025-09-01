using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallCheck : MonoBehaviour
{
    // Start is called before the first frame update
    PlayerMovement player;
    int collisionCount;
    void Start()
    {
        player = GetComponentInParent<PlayerMovement>();
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Terrain" && collision.name != "OneWayTilemap")
        {
            player.Walljumpable(true);
        }
        else
        {
            if (collision.tag == "PickupBlock" && player.GetUpgrades(4))
            {
                collision.GetComponent<PickupableManager>().ToggleArrow(true);
                player.Pickupable(true, collision.gameObject);
            }
        }


    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.tag == "Terrain" && collision.name != "OneWayTilemap")
        {
            player.Walljumpable(true);
        }
        else
        {
            if (collision.tag == "PickupBlock" && player.GetUpgrades(4))
            {
                collision.GetComponent<PickupableManager>().ToggleArrow(true);
                player.Pickupable(true, collision.gameObject);
            }
        }

    }

    private void OnTriggerExit2D(Collider2D collision)
    {

        player.Pickupable(false);
        player.Walljumpable(false);
        if (collision.tag == "PickupBlock")
        {
            collision.GetComponent<PickupableManager>().ToggleArrow(false);
        }

    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        player.Pickupable(false);
        player.Walljumpable(false);
    }

}
