using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeTextManager : MonoBehaviour
{
    float stayTime = 3f;
    bool goDown;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.y < Screen.height/12 && !goDown)
        {
            gameObject.transform.position += new Vector3(0, Time.deltaTime * 250);
        }

        if (transform.position.y >= Screen.height / 12)
        {
            stayTime -= Time.deltaTime;
        }
        if (stayTime <= 0)
        {

            goDown = true;
        }
        if (goDown)
        {

            gameObject.transform.position -= new Vector3(0, Time.deltaTime * 250);
        }
    }
}
