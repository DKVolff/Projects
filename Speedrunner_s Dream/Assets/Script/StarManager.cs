using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StarManager : MonoBehaviour
{
    float fadeColor;
    // Start is called before the first frame update
    void Start()
    {
        fadeColor = 1;
    }

    // Update is called once per frame
    void Update()
    {   
        fadeColor -= Time.deltaTime *2;
        transform.Rotate(new Vector3(0, 0, 3));
        GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, fadeColor);
        if(fadeColor <= 0)
        {
            Destroy(gameObject);
        }
    }
}
