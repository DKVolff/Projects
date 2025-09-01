using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class FallingObject : MonoBehaviour

{
    [SerializeField]
    GameObject particleEffect;
    [SerializeField]
    GameObject block;
    int collisions = 0;
    [SerializeField]
    bool doesParentMove;
    [SerializeField]
    GameObject sfxPlayer;
    [SerializeField]
    AudioClip destroyClip;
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
        if (collision.gameObject.tag == "Hitbox" || collision.gameObject.tag == "Hitbox2")
        {
            ExplodeCrate(Vector2.up * 2f, transform.position, 2);
            Destroy(this.gameObject);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collisions < 1)
        {

            if (collision.gameObject.tag == "Terrain" || collision.gameObject.tag == "PickupBlock")
            {

                if (!doesParentMove)
                    Instantiate(block, transform.position, Quaternion.identity, this.transform.parent);
                else
                    Instantiate(block, transform.position, Quaternion.identity, null);

                Destroy(this.gameObject);
            }
            else
            {
                ExplodeCrate(Vector2.up * 2f, transform.position, 2);
                Destroy(this.gameObject);
            }
            collisions++;
        }
    }


    public void ExplodeCrate(Vector2 velocity, Vector3 position, float size)
    {
        Instantiate(particleEffect, position, Quaternion.identity, null);
        Instantiate(particleEffect, position, Quaternion.identity, null);
        Instantiate(particleEffect, position, Quaternion.identity, null);
        Instantiate(particleEffect, position, Quaternion.identity, null);
        Instantiate(particleEffect, position, Quaternion.identity, null);
        var source = Instantiate(sfxPlayer);
        source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(0.95f, 1.05f);
        source.GetComponent<AudioSource>().PlayOneShot(destroyClip, 0.4f * PlayerPrefs.GetFloat("SFXVolume", 1));
        //smoke.GetComponent<Rigidbody2D>().velocity = velocity;
        //smoke.GetComponentInChildren<SpriteRenderer>().sprite = smokeEG;
        //smoke.transform.localScale = new Vector3(size, size);

    }
}
