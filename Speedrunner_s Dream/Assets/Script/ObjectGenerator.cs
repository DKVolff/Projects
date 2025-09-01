using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectGenerator : MonoBehaviour
{
    float timeVar = 0f;
    [SerializeField]
    float timer = 3f;
    [SerializeField]
    GameObject objectToSpawn;
    [SerializeField]
    int genLimit;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

        timeVar += Time.deltaTime;
        if (transform.childCount == genLimit)
        {
            timeVar = 0;
        }
        if (timeVar >= timer && transform.childCount < genLimit)
        {
            Instantiate(objectToSpawn, transform.position, Quaternion.identity, transform);
            timeVar = 0;
        }
    }
}
