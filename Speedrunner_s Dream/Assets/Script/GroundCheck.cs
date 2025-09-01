using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    // Start is called before the first frame update
    PlayerMovement player;
    [SerializeField]
    GameObject waterSplash;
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
        if (this.gameObject.name == "GroundCheck")
        {
            //Debug.Log(collision.tag);

        }
        if (collision.tag == "Terrain" || collision.tag == "PickupBlock")
        {
            if (transform.parent.GetComponent<Rigidbody2D>().velocity.y <= 1)
            {

                //player.LandSmoke(new Vector2(2, 0), new Vector3(0, 0.30f, 0), 1.2f);
                //player.LandSmoke(new Vector2(-2, 0), new Vector3(0, 0.30f, 0), 1.2f);
                player.RechargeJumps(0);
                player.isGroundedSet(true);
            }
        }
        if (collision.tag == "Water")
        {
            Instantiate(waterSplash, collision.ClosestPoint(transform.position), Quaternion.identity, null);
            player.RechargeJumps(0);
            player.OnWater(true);
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (this.gameObject.name == "GroundCheck")
        {
           // Debug.Log(collision.tag);

        }
        if (collision.tag == "Terrain" || collision.tag == "PickupBlock")
        {
            if (transform.parent.GetComponent<Rigidbody2D>().velocity.y <= 0)
            {

                player.RechargeJumps(0);
                player.isGroundedSet(true, false);
            }
        }
        if (collision.tag == "Water")
        {
            player.RechargeJumps(0);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Water")
        {

            Instantiate(waterSplash, collision.ClosestPoint(transform.position), Quaternion.identity, null);
            player.OnWater(false);
            player.RechargeJumps(0);
        }
        player.isGroundedSet(false);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {

        player.isGroundedSet(false);
    }


}
