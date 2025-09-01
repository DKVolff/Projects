using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomController : MonoBehaviour
{

    [SerializeField]
    float minXCamPos;
    [SerializeField]
    float minYCamPos;
    [SerializeField]
    float maxXCamPos;
    [SerializeField]
    float maxYCamPos;

    public bool hasUpgrade;
    public bool requiresDash;
    public bool requiresWalljump;
    public bool requiresFastFall;
    public bool requiresPickup;
    public bool requiresAttack;
    public int requiredJumps;

    public GameObject doorList;
    // Start is called before the first frame update
    void Start()
    {
        Camera.main.GetComponent<CameraController>().maxXCamPos = maxXCamPos;
        Camera.main.GetComponent<CameraController>().maxYCamPos = maxYCamPos;
        Camera.main.GetComponent<CameraController>().minXCamPos = minXCamPos;
        Camera.main.GetComponent<CameraController>().minYCamPos = minYCamPos;
    }

    // Update is called once per frame
    void Update()
    {

    }
}
