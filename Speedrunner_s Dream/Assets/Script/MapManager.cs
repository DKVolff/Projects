using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MapManager : MonoBehaviour
{
    [SerializeField]
    GameObject mapUi;
    [SerializeField]
    GameObject mapCell;
    [SerializeField]
    int roomId;
    [SerializeField]
    Sprite roomIcon;
    [SerializeField]
    bool wasVisited;
    [SerializeField]
    bool isKnown;
    [SerializeField]
    bool isHere;
    [SerializeField]
    GameObject youAreHere;
    [SerializeField]
    float[] positionXY = new float[2];
    bool updated;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (wasVisited && !updated)
        {
            var cell = Instantiate(mapCell, mapUi.transform);
            cell.GetComponent<Image>().sprite = roomIcon;
            cell.GetComponent<RectTransform>().anchoredPosition = new Vector3(positionXY[0], positionXY[1]);
            cell.name = "roomId = " + roomId;
            updated = true;
        }
        if (isHere)
        {
            youAreHere.GetComponent<RectTransform>().anchoredPosition = new Vector3(positionXY[0], positionXY[1]);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            wasVisited = true;
            isHere = true;
        }



    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            isHere = false;
        }



    }
}
