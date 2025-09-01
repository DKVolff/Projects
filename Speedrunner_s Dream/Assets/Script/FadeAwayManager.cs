using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeAwayManager : MonoBehaviour
{
    float rotation;
    Vector2 velocity;
    SpriteRenderer sr;
    Rigidbody2D rb;
    bool addForce;
    [SerializeField]
    float minMaxSpeed;
    [SerializeField]
    float minMaxSize;
    [SerializeField]
    bool spins;
    [SerializeField]
    bool fixedSize;
    void Start()
    {
        velocity = new Vector2(Random.Range(-minMaxSpeed, minMaxSpeed), Random.Range(minMaxSpeed, minMaxSpeed * 2));
        rotation = Random.Range(-5f, 5f);
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        addForce = false;
        if (!fixedSize)
        {
            var size = Random.Range(minMaxSize / 2, minMaxSize * 1.5f);
            transform.localScale = new Vector2(size, size);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (spins)
        {
            transform.Rotate(new Vector3(0, 0, rotation));
        }
        sr.color -= new Color(0, 0, 0, Time.deltaTime);
        if (!addForce)
        {
            rb.AddForce(velocity);
            addForce = true;
        }
        if (sr.color.a <= 0)
        {
            Destroy(gameObject);
        }

    }

}
