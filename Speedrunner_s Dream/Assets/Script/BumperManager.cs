using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BumperManager : MonoBehaviour
{
    [SerializeField]
    float bumperForce;
    [SerializeField]
    Animator anim;
    [SerializeField]
    GameObject sfxPlayer;
    [SerializeField]
    AudioClip bumpClip;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            var playerMovement = collision.GetComponent<PlayerMovement>();
            if (playerMovement.isFastFalling)
            {
                if (!anim.GetBool("Bumped"))
                {
                    anim.SetBool("Bumped", true);
                    var source = Instantiate(sfxPlayer);
                    source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(0.75f, 0.85f);
                    source.GetComponent<AudioSource>().PlayOneShot(bumpClip, 0.4f * PlayerPrefs.GetFloat("SFXVolume", 1));
                }
                collision.GetComponent<Rigidbody2D>().velocity = Vector2.up * bumperForce;
                playerMovement.RechargeJumps(-1);
            }
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            var playerMovement = collision.GetComponent<PlayerMovement>();
            if (playerMovement.isFastFalling)
            {
                if (!anim.GetBool("Bumped"))
                {
                    anim.SetBool("Bumped", true);
                    var source = Instantiate(sfxPlayer);
                    source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(0.75f, 0.85f);
                    source.GetComponent<AudioSource>().PlayOneShot(bumpClip, 0.4f * PlayerPrefs.GetFloat("SFXVolume", 1));
                }
                collision.GetComponent<Rigidbody2D>().velocity = Vector2.up * bumperForce;
                playerMovement.RechargeJumps(-1);
            }
        }
    }

    public void EndAnimation()
    {
        anim.SetBool("Bumped", false);
    }
}
