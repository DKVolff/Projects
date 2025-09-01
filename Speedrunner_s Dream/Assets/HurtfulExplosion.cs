using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using UnityEngine;

public class HurtfulExplosion : MonoBehaviour
{
    // Start is called before the first frame update
    public CircleCollider2D colider;
    public float disableTimer;
    public int extraExplosions;
    public bool isSimultaneous;
    public bool isHurtful;
    public float explosionInterval;
    public float explosionTimer;
    public float explosionErraticness;
    public float explosionMinSize;
    public float explosionMaxSize;
    public GameObject explosionMaterial;
    public bool isGenerated;
    [SerializeField]
    GameObject sfxPlayer;
    [SerializeField]
    AudioClip clip;
    bool playAudioOnce = false;
    void Start()
    {
        explosionTimer = explosionInterval;
        if (isGenerated)
        {
            transform.parent.transform.localScale = transform.parent.transform.localScale * UnityEngine.Random.Range(explosionMinSize, explosionMaxSize);
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        disableTimer -= Time.fixedDeltaTime;
        explosionTimer -= Time.fixedDeltaTime;
        if (disableTimer <= 0)
        {
            colider.enabled = false;
        }
        if (extraExplosions > 0)
        {
            if (explosionTimer <= 0)
            {
                if (!isSimultaneous)
                {
                    var explosion = Instantiate(explosionMaterial, transform.parent.transform.position
                        + new Vector3(UnityEngine.Random.Range(-explosionErraticness, explosionErraticness),
                        UnityEngine.Random.Range(-explosionErraticness, explosionErraticness)),
                        Quaternion.identity, null);

                    InheritExplosionData(explosion.transform.GetChild(0).gameObject);
                    explosionTimer = explosionInterval;
                    extraExplosions = 0;

                }
                else
                {
                    for (int i = 0; i <= extraExplosions; i++)
                    {
                        var explosion = Instantiate(explosionMaterial, transform.parent.transform.position
                                          + new Vector3(UnityEngine.Random.Range(-explosionErraticness, explosionErraticness),
                                          UnityEngine.Random.Range(-explosionErraticness, explosionErraticness)),
                                          Quaternion.identity, null);
                        InheritExplosionData(explosion.transform.GetChild(0).gameObject);
                        explosionTimer = explosionInterval;
                    }
                    if (!isGenerated)
                    {
                    }
                    extraExplosions = 0;
                }
            }
        }

        if (!playAudioOnce)
        {
            if (Physics2D.OverlapCircleAll(transform.position, 8f).Length > 0)
            {
                foreach (var item in Physics2D.OverlapCircleAll(transform.position, 8f))
                {
                    if (item.gameObject.name == "Player")
                    {

                        var source = Instantiate(sfxPlayer);
                        source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(1.8f, 1.9f);
                        source.GetComponent<AudioSource>().PlayOneShot(clip, 0.2f * PlayerPrefs.GetFloat("SFXVolume", 1));
                        playAudioOnce = true;
                    }
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player" && isHurtful)
        {
            collision.gameObject.GetComponent<PlayerMovement>().Takedamage(1 + (int)(collision.GetComponent<PlayerMovement>().roomsCleared / (22 - (collision.GetComponent<PlayerMovement>().difficulty * 2))));
        }
    }

    public void InheritExplosionData(GameObject explosion)
    {
        explosion.GetComponent<HurtfulExplosion>().disableTimer = disableTimer;
        if (isSimultaneous)
        {
            explosion.GetComponent<HurtfulExplosion>().extraExplosions = 0;

        }
        else
        {

            explosion.GetComponent<HurtfulExplosion>().extraExplosions = extraExplosions - 1;
        }
        explosion.GetComponent<HurtfulExplosion>().explosionInterval = explosionInterval;
        explosion.GetComponent<HurtfulExplosion>().explosionTimer = explosionInterval;
        explosion.GetComponent<HurtfulExplosion>().explosionErraticness = explosionErraticness;
        explosion.GetComponent<HurtfulExplosion>().explosionMinSize = explosionMinSize;
        explosion.GetComponent<HurtfulExplosion>().explosionMaxSize = explosionMaxSize;
        explosion.GetComponent<HurtfulExplosion>().explosionMaterial = explosionMaterial;
        explosion.GetComponent<HurtfulExplosion>().isSimultaneous = isSimultaneous;
        explosion.GetComponent<HurtfulExplosion>().isGenerated = true;
    }
}
