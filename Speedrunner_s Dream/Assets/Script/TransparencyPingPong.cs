using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TransparencyPingPong : MonoBehaviour
{
    [SerializeField]
    float transparencyValueLow;
    [SerializeField]
    float transparencyValueHigh;
    Color objectColor;
    bool goingUp;
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (GetComponent<Image>().color.a > 1)
            GetComponent<Image>().color = new Color(objectColor.r, objectColor.g, objectColor.b, 1);
        if (GetComponent<Image>().color.a < 0)
            GetComponent<Image>().color = new Color(objectColor.r, objectColor.g, objectColor.b, 0);
            objectColor = GetComponent<Image>().color;
            if (GetComponent<Image>().color.a >= transparencyValueHigh)
            {
                goingUp = false;
            }
            if (GetComponent<Image>().color.a <= transparencyValueLow)
            {
                goingUp = true;
            }

            if (!goingUp)
                GetComponent<Image>().color = new Color(objectColor.r, objectColor.g, objectColor.b, objectColor.a - Time.unscaledDeltaTime);
            else
                GetComponent<Image>().color = new Color(objectColor.r, objectColor.g, objectColor.b, objectColor.a + Time.unscaledDeltaTime);
    }
}
