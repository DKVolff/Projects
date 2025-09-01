using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PullScores : MonoBehaviour
{
    // Start is called before the first frame update
    public int scoreSlot;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        GetComponent<TextMeshProUGUI>().text = PlayerPrefs.GetString("RunnerName" + scoreSlot, "Slime") + " - Rooms: " + PlayerPrefs.GetInt("Rooms" +scoreSlot, 10000) + " - Score: "+ PlayerPrefs.GetInt("Score" + scoreSlot , 10);
    }
}
