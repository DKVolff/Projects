using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HatController : MonoBehaviour
{
    bool addedForce = false;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (transform.parent == null)
        {

            if (!addedForce)
            {

                this.GetComponent<Rigidbody2D>().AddForce(new Vector2(0.0f, 150f));
                addedForce = true;
            }
            this.GetComponent<SpriteRenderer>().color -= new Color(0, 0, 0, Time.deltaTime * 1.5f);
        }
    }
}
