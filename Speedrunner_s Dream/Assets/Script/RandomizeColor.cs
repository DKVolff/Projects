using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomizeColor : MonoBehaviour
{
    [SerializeField]
    SpriteRenderer sr;
    // Start is called before the first frame update
    void Start()
    {



        sr.color = Random.ColorHSV(0, 1, .5f, 1, 1, 1, .5f, .5f);
    }

    // Update is called once per frame
    void Update()
    {

    }
}
