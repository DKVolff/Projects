using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeGenerator : MonoBehaviour
{
    public GameObject dash;
    public GameObject star;
    public GameObject rock;
    public GameObject gloves;
    public GameObject gloves2;
    public GameObject sword1;
    public GameObject sword2;
    public GameObject sword3;
    public GameObject bubble;
    public GameObject feather1;
    public GameObject feather2;
    public GameObject heart;
    public GameObject damage;
    public GameObject defense;
    public List<GameObject> allPossibleUpgrades = new List<GameObject>();
    public float randomUpgrade;
    PlayerMovement player;
    // Start is called before the first frame update
    void OnEnable()
    {
        randomUpgrade = Random.Range(0, 100);

        allPossibleUpgrades.Clear();

        player = GameObject.Find("Player").GetComponent<PlayerMovement>();
        if (!player.hasFastFall && !player.hasPickup && !player.hasAttack)
        {


            allPossibleUpgrades.Add(rock);

            allPossibleUpgrades.Add(gloves);

            allPossibleUpgrades.Add(sword1);
        }
        else
        {
            if (!player.hasFastFall)
            {
                allPossibleUpgrades.Add(rock);
            }
            if (!player.hasPickup)
            {
                allPossibleUpgrades.Add(gloves);

            }
            if (!player.hasAttack)
            {
                allPossibleUpgrades.Add(sword1);
            }
            if (!player.hasDash)
            {
                allPossibleUpgrades.Add(dash);
            }
            if (!player.hasWalljump)
            {
                allPossibleUpgrades.Add(star);
            }

            if (player.hasAttack)
            {
                if (!player.hasPowerfulAttack)
                {
                    allPossibleUpgrades.Add(sword2);
                }
            }
            if (player.hasAttack || player.hasPowerfulAttack)
            {
                if (player.hasPickup && player.baseAttackCooldown >.3f)
                {
                    
                    allPossibleUpgrades.Add(gloves2);
                }
            }
            if (player.hasPowerfulAttack)
            {
                if (!player.hasEnchantedAttack)
                {
                    allPossibleUpgrades.Add(sword3);
                }
            }
            if (!player.hasBubble)
            {
                allPossibleUpgrades.Add(bubble);
            }
            if (player.maxJumps <= 1)
            {
                allPossibleUpgrades.Add(feather1);
            }
            if (player.maxJumps == 2)
            {
                allPossibleUpgrades.Add(feather2);
            }
        }
        if (allPossibleUpgrades.Count > 0)
        {
            Instantiate(allPossibleUpgrades[Random.Range(0, allPossibleUpgrades.Count)], transform.position, Quaternion.identity, transform.parent);
        }
        else
        {
            if(randomUpgrade < 60)
            {

                Instantiate(heart, transform.position, Quaternion.identity, transform.parent);
            }
            else
            {
                if(randomUpgrade < 85)
                {

                    Instantiate(damage, transform.position, Quaternion.identity, transform.parent);
                }
                else
                {
                    Instantiate(defense, transform.position, Quaternion.identity, transform.parent);

                }
            }
        }
        Destroy(gameObject);




    }

    // Update is called once per frame
    void Update()
    {

    }
}
