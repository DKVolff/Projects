using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestBackground : MonoBehaviour
{
    float rotation;
    // Start is called before the first frame update
    void Start()
    {
        rotation = Random.Range(-.2f, .2f);
    }

    // Update is called once per frame
    void Update()
    {

            transform.Rotate(new Vector3(0, 0, rotation));

    }
}
