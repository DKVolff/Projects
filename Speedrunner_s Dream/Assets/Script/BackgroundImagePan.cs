using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundImagePan : MonoBehaviour
{
    public float panStrength = 3;
    public bool isVerticalOnly = false;
    public bool isHorizontalOnly = false;
    public float verticalOffset = 0;
    public float horizontalOffset = 0;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (isVerticalOnly)
        {
            this.transform.position = new Vector3(this.transform.position.x + horizontalOffset, Camera.main.transform.position.y / panStrength + verticalOffset);
        }
        else if (isHorizontalOnly)
        {
            this.transform.position = new Vector3(Camera.main.transform.position.x / panStrength + horizontalOffset, this.transform.position.y + verticalOffset);
        }
        else
        {
            this.transform.position = new Vector3(Camera.main.transform.position.x / panStrength + horizontalOffset, Camera.main.transform.position.y / panStrength + verticalOffset);
        }


    }
}
