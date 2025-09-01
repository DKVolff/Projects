using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class FPSCounter : MonoBehaviour
{
    List<float> averageFrames = new List<float>();
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        averageFrames.Add((1 / Time.deltaTime));
        if (averageFrames.Count >= 60)
        {

            this.GetComponent<TextMeshProUGUI>().text = "FPS: " + averageFrames.Average().ToString("F1");
            averageFrames.Clear();
        }
    }
}
