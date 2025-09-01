
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField]
    Rigidbody2D rb2d;

    public float moveSpeed;
    public float moveSpeedFast;
    public bool isFast;
    [SerializeField]
    bool isRanged;
    [SerializeField]
    bool isMelee;
    [SerializeField]
    bool isStationary;
    [SerializeField]
    int attackPattern;
    [SerializeField]
    bool stopWhileAttacking;
    [SerializeField]
    EnemyShotManager enemyShot;
    [SerializeField]
    EnemyAttackManager enemyAttack;
    [SerializeField]
    int damage;
    [SerializeField]
    GameObject chockEffect;
    [SerializeField]
    GameObject gearPiece1;
    [SerializeField]
    GameObject gearPiece2;
    [SerializeField]
    EnemyMovementChecks emc;
    bool isBeingHit;
    float stunTime;
    float baseStunTime = .3f;
    [SerializeField]
    GameObject explosion;
    [SerializeField]
    int health;
    float damageCooldown;
    float baseDamageCooldown = .3f;
    [SerializeField]
    bool turnAround;
    [SerializeField]
    bool isGroundedUnit;
    float fallSpeed = 0;
    [SerializeField]
    float pointYield;
    [SerializeField]
    GameObject scorePopUpPrefab;
    GameObject playerObject;
    [SerializeField]
    GameObject sfxPlayer;
    [SerializeField]
    AudioClip getHurtClip;
    [SerializeField]
    AudioClip dieClip;
    [SerializeField]
    GameObject hat;
    [SerializeField]
    bool destroyParent;
    [SerializeField]
    float moveTowardsRange = 6f;
    [SerializeField]
    float moveTowardsMultiplier = 1f;
    [SerializeField]
    bool moveTowards = false;
    [SerializeField]
    bool isAlert = false;
    // Start is called before the first frame update
    void Start()
    {
        if (turnAround)
        {
            moveSpeed *= -1;
        }
        playerObject = GameObject.Find("Player");
        if (emc != null)
        {

            if (emc.isFlipped)
            {
                transform.rotation = new Quaternion(0, 180, 0, 0);
                moveSpeed *= -1;
            }
        }
        damage += (int)(playerObject.GetComponent<PlayerMovement>().roomsCleared / (22 - (playerObject.GetComponent<PlayerMovement>().difficulty * 2)));
        health += (int)(playerObject.GetComponent<PlayerMovement>().roomsCleared / (22 - (playerObject.GetComponent<PlayerMovement>().difficulty * 2)));
        moveSpeed = moveSpeed * (1 + (playerObject.GetComponent<PlayerMovement>().roomsCleared / (75 - (playerObject.GetComponent<PlayerMovement>().difficulty * 2))));
        moveSpeedFast = moveSpeedFast * (1 + (playerObject.GetComponent<PlayerMovement>().roomsCleared / (75 - (playerObject.GetComponent<PlayerMovement>().difficulty * 2))));

    }

    // Update is called once per frame
    void Update()
    {
        damageCooldown -= Time.deltaTime;
        if (health <= 0)
        {
            var source = Instantiate(sfxPlayer);
            source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(0.95f, 1.05f);
            source.GetComponent<AudioSource>().PlayOneShot(dieClip, 0.5f * PlayerPrefs.GetFloat("SFXVolume", 1));
            var scoreValue = pointYield * playerObject.GetComponent<PlayerMovement>().difficulty;

            playerObject.GetComponent<PlayerMovement>().scoreboard += scoreValue;
            playerObject.GetComponent<PlayerMovement>().scoreForTime += scoreValue;
            scorePopUpPrefab.GetComponentInChildren<TextMeshPro>().text = scoreValue.ToString();
            Instantiate(scorePopUpPrefab, transform.position, Quaternion.identity, null);
            Instantiate(explosion, transform.position, Quaternion.identity, null);
            ExplodeParticles();
            //Talvez precise de um if colocando "if destroyParent é true" então destruir o pai em vez do proprio GO
            if (destroyParent)
            {
                Destroy(transform.parent.gameObject);
            }
            Destroy(gameObject);
        }

    }
    void FixedUpdate()
    {
        if (moveTowards)
        {
            if (!isGroundedUnit)
            {
                if (Physics2D.OverlapCircle(transform.position, moveTowardsRange, LayerMask.GetMask("Player")) != null)
                {
                    GetComponentInChildren<Animator>().speed = 1.5f;
                    if (transform.position.x < playerObject.transform.position.x)
                    {
                        this.GetComponentInChildren<SpriteRenderer>().flipX = false;
                    }
                    else
                    {
                        this.GetComponentInChildren<SpriteRenderer>().flipX = true;

                    }
                    transform.position = Vector2.MoveTowards(transform.position, playerObject.transform.position, moveSpeed * Time.deltaTime);
                }
                else
                {
                    GetComponentInChildren<Animator>().speed = 1f;
                }
            }
            else
            {
                if (Physics2D.OverlapCircle(transform.position, moveTowardsRange, LayerMask.GetMask("Player")) != null)
                {
                    if (transform.position.x < playerObject.transform.position.x && emc.isFlipped)
                    {
                        transform.rotation = new Quaternion(0, 0, 0, 0);
                        emc.isFlipped = false;
                        moveSpeed *= -1;
                    }
                    else if (transform.position.x > playerObject.transform.position.x && !emc.isFlipped)
                    {
                        transform.rotation = new Quaternion(0, 180, 0, 0);
                        emc.isFlipped = true;
                        moveSpeed *= -1;
                    }
                }
            }
        }
        if (isAlert)
        {
            if (Physics2D.OverlapCircle(transform.position, moveTowardsRange, LayerMask.GetMask("Player")) != null && !isFast)
            {

                GetComponent<Animator>().speed *= moveSpeedFast;
                moveSpeed *= moveSpeedFast;
                isFast = true;

            }
            else if (Physics2D.OverlapCircle(transform.position, moveTowardsRange, LayerMask.GetMask("Player")) == null && isFast)
            {
                GetComponent<Animator>().speed /= moveSpeedFast;

                moveSpeed /= moveSpeedFast;
                isFast = false;
            }
        }

        if (isBeingHit)
        {
            stunTime -= Time.deltaTime;
        }
        if (stunTime <= 0)
        {
            isBeingHit = false;
            stunTime = baseStunTime;
        }
        if (!isStationary && !isBeingHit)
        {
            if (!isGroundedUnit)
            {
                if (isRanged)
                {
                    if (enemyShot.isShooting && stopWhileAttacking)
                    {
                        rb2d.velocity = new Vector2(0, 0);
                    }
                    else
                    {
                        rb2d.velocity = new Vector2(moveSpeed, 0);
                    }
                }
                else if (isMelee)
                {
                    if (enemyAttack.isAttacking && stopWhileAttacking)
                    {
                        rb2d.velocity = new Vector2(0, 0);
                    }
                    else
                    {
                        rb2d.velocity = new Vector2(moveSpeed, 0);
                    }
                }
                else
                {
                    if (rb2d != null)
                    {
                        rb2d.velocity = new Vector2(moveSpeed, 0);
                    }
                }
            }
            else
            {
                if (isRanged)
                {
                    if (enemyShot.isShooting && stopWhileAttacking)
                    {
                        rb2d.velocity = new Vector2(0, rb2d.velocity.y);
                    }
                    else
                    {
                        rb2d.velocity = new Vector2(moveSpeed, rb2d.velocity.y);
                    }
                }
                else if (isMelee)
                {
                    if (enemyAttack.isAttacking && stopWhileAttacking)
                    {
                        rb2d.velocity = new Vector2(0, rb2d.velocity.y);
                    }
                    else
                    {
                        rb2d.velocity = new Vector2(moveSpeed, rb2d.velocity.y);
                    }
                }
                else
                {
                    if (rb2d != null)
                    {
                        rb2d.velocity = new Vector2(moveSpeed, 0);
                    }
                }
            }

        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.tag == "Player")
        {
            if (collision.gameObject.GetComponent<PlayerMovement>().isFastFalling)
            {
                if (transform.tag != "Enemy")
                {
                    collision.gameObject.GetComponent<PlayerMovement>().Takedamage(damage);
                }
                collision.GetComponent<Rigidbody2D>().velocity = Vector2.up * 6;
                collision.GetComponent<PlayerMovement>().RechargeJumps(-1);
                Takedamage(1 + collision.GetComponent<PlayerMovement>().damage);
            }
            else
            {
                if (damageCooldown <= 0)
                    collision.gameObject.GetComponent<PlayerMovement>().Takedamage(damage);
            }

        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {

        if (collision.tag == "Player")
        {
            if (collision.gameObject.GetComponent<PlayerMovement>().isFastFalling)
            {
                if (transform.tag != "Enemy")
                {
                    collision.gameObject.GetComponent<PlayerMovement>().Takedamage(damage);
                }
                collision.GetComponent<Rigidbody2D>().velocity = Vector2.up * 6;
                collision.GetComponent<PlayerMovement>().RechargeJumps(-1);
                Takedamage(1 + collision.GetComponent<PlayerMovement>().damage);
            }
            else
            {
                if (damageCooldown <= 0)
                    collision.gameObject.GetComponent<PlayerMovement>().Takedamage(damage);
            }
        }

    }
    public void Takedamage(int value)
    {
        if (hat != null)
        {
            hat.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
            hat.transform.parent = null;
        }
        if (health > 0)
        {
            var source = Instantiate(sfxPlayer);
            source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(0.95f, 1.05f);
            source.GetComponent<AudioSource>().PlayOneShot(getHurtClip, 1 * PlayerPrefs.GetFloat("SFXVolume", 1));
        }
        damageCooldown = baseDamageCooldown;
        isBeingHit = true;
        if (health > 1)
            Instantiate(chockEffect, transform.position, Quaternion.identity, transform);
        //Instantiate particulas

        ExplodeParticles();
        //knockback
        if (!isStationary && emc != null)
        {
            if (emc.isFlipped)
            {

                rb2d.velocity = new Vector2(0f, rb2d.velocity.y);
            }
            else
            {

                rb2d.velocity = new Vector2(0f, rb2d.velocity.y);
            }
        }
        health -= value;
        //reduzir vida

    }
    public void ExplodeParticles()
    {
        Instantiate(gearPiece1, transform.position, Quaternion.identity, null);
        Instantiate(gearPiece1, transform.position, Quaternion.identity, null);
        Instantiate(gearPiece2, transform.position, Quaternion.identity, null);
        Instantiate(gearPiece2, transform.position, Quaternion.identity, null);
    }
}
