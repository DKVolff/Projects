using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyShotManager : MonoBehaviour
{
    [SerializeField]
    GameObject projectile;
    [SerializeField]
    GameObject firePoint;
    [SerializeField]
    GameObject shotIndicator;
    [SerializeField]
    float baseShotCooldown;
    [SerializeField]
    float shotSpeed;
    float shotCooldown;
    [SerializeField]
    TurretRotationManager rotationManager;
    [SerializeField]
    Animator anim;
    public bool isShooting;
    public bool alwaysShoot;
    public bool shootWithAnimation;
    [SerializeField]
    GameObject sfxPlayer;
    [SerializeField]
    AudioClip clip;
    // Start is called before the first frame update
    void Start()
    {
        baseShotCooldown -= GameObject.Find("Player").GetComponent<PlayerMovement>().roomsCleared / (100 - (GameObject.Find("Player").GetComponent<PlayerMovement>().difficulty));
        shotSpeed = shotSpeed * (1 + (GameObject.Find("Player").GetComponent<PlayerMovement>().roomsCleared / (100 - (GameObject.Find("Player").GetComponent<PlayerMovement>().difficulty * 2))));
        if(baseShotCooldown <= 0.4f)
        {
            baseShotCooldown = 0.4f;
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        shotCooldown -= Time.fixedDeltaTime;

        if (shotCooldown <= 0f)
        {
            if (rotationManager.targetObject != null)
            {
                isShooting = true;
                anim.SetTrigger("isShooting");


            }
            else
            if (alwaysShoot)
            {
                if (shootWithAnimation)
                {

                    isShooting = true;
                    anim.SetBool("isShooting", true);
                }
                else
                {

                    isShooting = true;
                    Shoot();
                }
            }

            shotCooldown = baseShotCooldown;
        }

    }

    public void Shoot()
    {

        var source = Instantiate(sfxPlayer);
        source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(1.8f, 1.9f);
        source.GetComponent<AudioSource>().PlayOneShot(clip, 0.2f * PlayerPrefs.GetFloat("SFXVolume", 1));

        var bullet = Instantiate(projectile, firePoint.transform.position, Quaternion.identity, transform.parent.parent.parent);
        var shotSmoke = Instantiate(shotIndicator, firePoint.transform.position, firePoint.transform.rotation, transform.parent.parent.parent);
        shotSmoke.GetComponent<Rigidbody2D>().velocity = firePoint.transform.up / 3;
        var shotSmoke2 = Instantiate(shotIndicator, firePoint.transform.position, firePoint.transform.rotation, transform.parent.parent.parent);
        shotSmoke2.GetComponent<Rigidbody2D>().velocity = firePoint.transform.up * 2;
        shotSmoke2.transform.localScale = shotSmoke2.transform.localScale / 3;

        var bulletManager = bullet.GetComponent<Rigidbody2D>();
        bulletManager.velocity = firePoint.transform.up * shotSpeed;
        isShooting = false;
    }

    public void EndShoot()
    {

        anim.SetBool("isShooting", false);
    }
}
