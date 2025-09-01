using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MinorUpgradeGenerator : MonoBehaviour

{
    public GameObject heart;
    public GameObject damage;
    public GameObject defense;

    public float randomUpgrade;

    // Start is called before the first frame update
    void OnEnable()
    {

        randomUpgrade = Random.Range(0, 100);
        if (randomUpgrade < 60)
        {

            Instantiate(heart, transform.position, Quaternion.identity, transform.parent);
        }
        else
        {
            if (randomUpgrade < 85)
            {

                Instantiate(damage, transform.position, Quaternion.identity, transform.parent);
            }
            else
            {
                Instantiate(defense, transform.position, Quaternion.identity, transform.parent);

            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
