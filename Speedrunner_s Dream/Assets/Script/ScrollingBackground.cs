using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{
    [SerializeField]
    bool isHighSpeed;
    [SerializeField]
    float nextSpawnPositionX;
    [SerializeField]
    float speed;
    [SerializeField]
    GameObject backgroundObject;
    bool hasSpawned;
    [SerializeField]
    bool isFirst = false;
    Vector3 startPos;
    // Start is called before the first frame update
    void Start()
    {
        startPos = transform.position;
        if (isFirst)
        {
            Instantiate(backgroundObject, transform.position + new Vector3(nextSpawnPositionX, 0, 0), Quaternion.identity, transform.parent);
        }
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.position += new Vector3(speed / 100, 0, 0);
        if (transform.position.x <= (startPos.x - (nextSpawnPositionX)) && !hasSpawned && !isFirst)
        {
            Instantiate(backgroundObject, transform.position + new Vector3(nextSpawnPositionX, 0, 0), Quaternion.identity, transform.parent);
            hasSpawned = true;
        }

        if (transform.position.x <= (startPos.x - 2 * (nextSpawnPositionX)))
        {
            Destroy(gameObject);
        }
    }
}
