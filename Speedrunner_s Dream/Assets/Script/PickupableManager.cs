using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickupableManager : MonoBehaviour
{
    
    public GameObject particleEffect;
    
    public GameObject pickupBlock;
    public GameObject thrownBlock; 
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
        if(transform.parent.tag == "Player")
        {
            GetComponent<BoxCollider2D>().enabled = false;
            GetComponent<EdgeCollider2D>().enabled = false;
            ToggleArrow(false);
        }
    }

    public void ToggleArrow(bool value)
    {
        transform.GetChild(0).gameObject.SetActive(value);
    }

    private void OnTriggerEnter2D(Collider2D collision)

    {
        if (collision.gameObject.tag == "Hitbox" || collision.gameObject.tag == "Hitbox2")
        {
            ExplodeCrate(Vector2.up * 2f, transform.position, 2);
            Destroy(this.gameObject);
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
