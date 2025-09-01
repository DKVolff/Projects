using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CanvasInfoManager : MonoBehaviour
{
    [SerializeField]
    GameObject player;
    [SerializeField]
    GameObject lifeOrbPosition;
    [SerializeField]
    GameObject lifeOrb;
    PlayerMovement playerStatus;
    List<GameObject> healthOrbs = new List<GameObject>();
    [SerializeField]
    float healthDistance;
    int totalHealthCalc;
    int currentHealthOrbs;
    int instantiatedOrbs;
    [Header("Indicators")]
    [SerializeField]
    GameObject dashIndicator;
    [SerializeField]
    GameObject swordIndicator;
    [SerializeField]
    GameObject goldenSwordIndicator;
    [SerializeField]
    GameObject enchantedSwordIndicator;
    [SerializeField]
    GameObject featherIndicator;
    [SerializeField]
    GameObject goldenFeatherIndicator;
    [SerializeField]
    GameObject glovesIndicator;
    [SerializeField]
    GameObject betterGlovesIndicator;
    [SerializeField]
    GameObject rockIndicator;
    [SerializeField]
    GameObject starIndicator;
    [SerializeField]
    GameObject bubbleIndicator;
    [Header("IngameIndicators")]
    [SerializeField]
    GameObject dashIndicatorIg;
    [SerializeField]
    GameObject swordIndicatorIg;
    [SerializeField]
    GameObject goldenSwordIndicatorIg;
    [SerializeField]
    GameObject enchantedSwordIndicatorIg;
    [SerializeField]
    GameObject featherIndicatorIg;
    [SerializeField]
    GameObject goldenFeatherIndicatorIg;
    [SerializeField]
    GameObject glovesIndicatorIg;
    [SerializeField]
    GameObject betterGlovesIndicatorIg;
    [SerializeField]
    GameObject rockIndicatorIg;
    [SerializeField]
    GameObject starIndicatorIg;
    [SerializeField]
    GameObject bubbleIndicatorIg;


    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.Find("Player");
        playerStatus = player.GetComponent<PlayerMovement>();


    }

    // Update is called once per frame
    void Update()
    {

        if (player != null)
        {


            dashIndicator.SetActive(playerStatus.GetUpgrades(1));
            rockIndicator.SetActive(playerStatus.GetUpgrades(3));
            starIndicator.SetActive(playerStatus.GetUpgrades(6));
            bubbleIndicator.SetActive(playerStatus.GetUpgrades(10));

            if (playerStatus.GetUpgrades(11))
            {
                betterGlovesIndicator.SetActive(true);
                glovesIndicator.SetActive(false);
            }
            else if (playerStatus.GetUpgrades(4))
            {
                betterGlovesIndicator.SetActive(false);
                glovesIndicator.SetActive(true);
            }
            else
            {
                betterGlovesIndicator.SetActive(false);
                glovesIndicator.SetActive(false);
            }
            //glovesIndicator.SetActive(playerStatus.GetUpgrades(4));
            //betterGlovesIndicator.SetActive(playerStatus.GetUpgrades(11));

            if (playerStatus.GetUpgrades(8))
            {
                goldenFeatherIndicator.SetActive(true);
                featherIndicator.SetActive(false);
            }
            else if (playerStatus.GetUpgrades(7))
            {
                featherIndicator.SetActive(true);
                goldenFeatherIndicator.SetActive(false);
            }
            else
            {
                goldenFeatherIndicator.SetActive(false);
                featherIndicator.SetActive(false);
            }

            if (playerStatus.GetUpgrades(9))
            {
                enchantedSwordIndicator.SetActive(true);
                goldenSwordIndicator.SetActive(false);
                swordIndicator.SetActive(false);
            }
            else if (playerStatus.GetUpgrades(5))
            {
                enchantedSwordIndicator.SetActive(false);
                goldenSwordIndicator.SetActive(true);
                swordIndicator.SetActive(false);
            }
            else if (playerStatus.GetUpgrades(2))
            {
                enchantedSwordIndicator.SetActive(false);
                goldenSwordIndicator.SetActive(false);
                swordIndicator.SetActive(true);
            }
            else
            {
                enchantedSwordIndicator.SetActive(false);
                goldenSwordIndicator.SetActive(false);
                swordIndicator.SetActive(false);
            }


            dashIndicatorIg.SetActive(playerStatus.GetUpgrades(1));
            rockIndicatorIg.SetActive(playerStatus.GetUpgrades(3));
            starIndicatorIg.SetActive(playerStatus.GetUpgrades(6));
            bubbleIndicatorIg.SetActive(playerStatus.GetUpgrades(10));

            if (playerStatus.GetUpgrades(11))
            {
                betterGlovesIndicatorIg.SetActive(true);
                glovesIndicatorIg.SetActive(false);
            }
            else if (playerStatus.GetUpgrades(4))
            {
                betterGlovesIndicatorIg.SetActive(false);
                glovesIndicatorIg.SetActive(true);
            }
            else
            {
                betterGlovesIndicatorIg.SetActive(false);
                glovesIndicatorIg.SetActive(false);
            }


            if (playerStatus.GetUpgrades(8))
            {
                goldenFeatherIndicatorIg.SetActive(true);
                featherIndicatorIg.SetActive(false);
            }
            else if (playerStatus.GetUpgrades(7))
            {
                featherIndicatorIg.SetActive(true);
                goldenFeatherIndicatorIg.SetActive(false);
            }
            else
            {
                goldenFeatherIndicatorIg.SetActive(false);
                featherIndicatorIg.SetActive(false);
            }

            if (playerStatus.GetUpgrades(9))
            {
                enchantedSwordIndicatorIg.SetActive(true);
                goldenSwordIndicatorIg.SetActive(false);
                swordIndicatorIg.SetActive(false);
            }
            else if (playerStatus.GetUpgrades(5))
            {
                enchantedSwordIndicatorIg.SetActive(false);
                goldenSwordIndicatorIg.SetActive(true);
                swordIndicatorIg.SetActive(false);
            }
            else if (playerStatus.GetUpgrades(2))
            {
                enchantedSwordIndicatorIg.SetActive(false);
                goldenSwordIndicatorIg.SetActive(false);
                swordIndicatorIg.SetActive(true);
            }
            else
            {
                enchantedSwordIndicatorIg.SetActive(false);
                goldenSwordIndicatorIg.SetActive(false);
                swordIndicatorIg.SetActive(false);
            }



        }


    }
}
