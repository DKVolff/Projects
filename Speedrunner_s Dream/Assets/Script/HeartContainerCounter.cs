using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HeartContainerCounter : MonoBehaviour
{
    [SerializeField]
    bool isHeart;
    [SerializeField]
    bool isSword;
    [SerializeField]
    bool isShield;
    [SerializeField]
    bool isCoins;
    PlayerMovement player;
    
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.Find("Player").GetComponent<PlayerMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        if(isHeart)
        {

            this.GetComponent<TextMeshProUGUI>().text = ((player.maxHealth - 10) / 4).ToString() + " x";
        }
        if (isSword)
        {

            this.GetComponent<TextMeshProUGUI>().text = player.damage.ToString() + " x";
        }
        if (isShield)
        {

            this.GetComponent<TextMeshProUGUI>().text = player.defense.ToString() + " x";
        }
        if (isCoins)
        {

            this.GetComponent<TextMeshProUGUI>().text = player.coins.ToString() + " x";
        }
    }
}
