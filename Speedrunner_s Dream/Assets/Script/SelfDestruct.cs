using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class SelfDestruct : MonoBehaviour
{
    public bool selfDestructIfNoChildren = false;
    public float selfDestructTime = 1f;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        selfDestructTime -= Time.deltaTime;
        if (selfDestructTime <= 0)
        {
            Destroy(gameObject);
        }
        if (selfDestructIfNoChildren)
        {
            if (transform.childCount <= 0)
                Destroy(gameObject);
        }
    }

    public void DestroyItself()
    {
        Destroy(gameObject);
    }
    public void DestroyParent()
    {
        Destroy(gameObject.transform.parent.gameObject);
    }
}
