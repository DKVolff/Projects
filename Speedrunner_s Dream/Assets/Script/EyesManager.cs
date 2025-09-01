using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EyesManager : MonoBehaviour
{
    // Start is called before the first frame update
    float blinkInterval = 1f;
    int blinks;
    Animator anim;
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {

        anim.SetInteger("Blinks", blinks);
        blinkInterval -= Time.unscaledDeltaTime;
        if(blinkInterval <= 0)
        {
            blinks = Random.Range(1, 3);
            blinkInterval += Random.Range(5, 15);
        }
    }
    public void ConsumeBlink()
    {
        blinks--;
    }
}
