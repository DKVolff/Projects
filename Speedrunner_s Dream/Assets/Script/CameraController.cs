using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameObject player;

    public float minXCamPos;
    public float minYCamPos;
    public float maxXCamPos;
    public float maxYCamPos;


    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (player != null)
        {
            this.transform.position = new Vector3(player.transform.position.x, player.transform.position.y + 0.75f, -1);


            if (this.transform.position.x >= maxXCamPos)
            {
                this.transform.position = new Vector3(maxXCamPos, player.transform.position.y + 0.75f, -1);
                if (this.transform.position.y >= maxYCamPos)
                    this.transform.position = new Vector3(maxXCamPos, maxYCamPos, -1);

                if (this.transform.position.y <= minYCamPos)
                    this.transform.position = new Vector3(maxXCamPos, minYCamPos, -1);
            }
            if (this.transform.position.x <= minXCamPos)
            {
                this.transform.position = new Vector3(minXCamPos, player.transform.position.y + 0.75f, -1);
                if (this.transform.position.y >= maxYCamPos)
                    this.transform.position = new Vector3(minXCamPos, maxYCamPos, -1);

                if (this.transform.position.y <= minYCamPos)
                    this.transform.position = new Vector3(minXCamPos, minYCamPos, -1);
            }

            if (this.transform.position.y >= maxYCamPos)
            {
                this.transform.position = new Vector3(player.transform.position.x, maxYCamPos, -1);
                if (this.transform.position.x >= maxXCamPos)
                    this.transform.position = new Vector3(maxXCamPos, maxYCamPos, -1);

                if (this.transform.position.x <= minXCamPos)
                    this.transform.position = new Vector3(minXCamPos, maxYCamPos, -1);
            }

            if (this.transform.position.y <= minYCamPos)
            {
                this.transform.position = new Vector3(player.transform.position.x, minYCamPos, -1);
                if (this.transform.position.x >= maxXCamPos)
                    this.transform.position = new Vector3(maxXCamPos, minYCamPos, -1);

                if (this.transform.position.x <= minXCamPos)
                    this.transform.position = new Vector3(minXCamPos, minYCamPos, -1);
            }
        }

    }
}

//if (this.transform.position.x >= maxXCamPos)
//    this.transform.position = new Vector3(maxXCamPos, player.transform.position.y, -1);

//if (this.transform.position.x <= minXCamPos)
//    this.transform.position = new Vector3(minXCamPos, player.transform.position.y, -1);

//if (this.transform.position.y >= maxYCamPos)
//    this.transform.position = new Vector3(player.transform.position.x, maxYCamPos, -1);

//if (this.transform.position.y <= minYCamPos)
//    this.transform.position = new Vector3(player.transform.position.x, minYCamPos, -1);