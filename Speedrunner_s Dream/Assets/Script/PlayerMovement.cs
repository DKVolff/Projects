
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;
public class PlayerMovement : MonoBehaviour
{

    public Rigidbody2D rb;
    SpriteRenderer sr;
    Animator an;
    [SerializeField]
    float jumpForce;
    [SerializeField]
    float baseMoveSpeed;
    [SerializeField]
    float moveSpeed;
    [SerializeField]
    float dashSpeed;
    int currentJumps;

    bool isFlipped;
    bool isDashing;
    bool isFalling;
    public bool isFastFalling;
    public bool canFastFall;
    float fastFallingCooldown;
    float baseFastFallingCooldown = .4f;
    float dashDuration;
    float dashCooldown;
    [SerializeField]
    float maxDashDuration;
    bool canWalljump;
    bool isWalljumping;
    bool walljumpingLeft;
    bool walljumpingRight;
    float walljumpingTimer;
    float walljumpingDuration = .2f;
    public bool isGrounded = true;
    bool canPickup;
    GameObject nearbyObject;
    [SerializeField]
    GameObject pickupablePrefab;
    [SerializeField]
    GameObject pickedupObjectPosition;
    GameObject pickedupObject;
    [SerializeField]
    GameObject thrownObjectPrefab;
    [SerializeField]
    GameObject throwPosition;
    GameObject thrownObject;
    [SerializeField]
    float throwSpeed;
    [SerializeField]
    GameObject attackPosition;
    [SerializeField]
    GameObject attackUpPosition;
    [SerializeField]
    GameObject attackPrefab;
    [SerializeField]
    GameObject attackPrefab2;
    [SerializeField]
    GameObject powerUp;
    [SerializeField]
    GameObject rechargeFall;
    [SerializeField]
    GameObject beamRecharged;
    float attackCooldown;
    public float baseAttackCooldown = .45f;
    float swordBeamCooldown;
    float baseSwordBeamCooldown = 1f;
    [SerializeField]
    GameObject swordBeam;
    [SerializeField]
    GameObject swordBeamUp;
    float bubbleCooldown;
    float baseBubbleCooldown = 10f;
    [SerializeField]
    bool bubbleIsUp;
    [SerializeField]
    GameObject bubbleGameobject;

    [SerializeField]
    GameObject gameStateManager;

    public GameObject extraStuff;

    [Header("Effects")]
    [SerializeField]
    GameObject landSmoke;
    [SerializeField]
    GameObject eyes;
    [SerializeField]
    GameObject trail;
    public TrailRenderer trailRenderer;
    float smokeInterval = .1f;
    float jumpWaveInterval = .2f;
    [SerializeField]
    GameObject jumpIndicator;
    [SerializeField]
    GameObject wallJumpIndicator;
    [Header("EffectGraphics")]
    [SerializeField]
    Sprite starEG;
    [SerializeField]
    Sprite smokeEG;
    [SerializeField]
    Sprite bubbleEG;
    [SerializeField]
    GameObject backSword;
    [SerializeField]
    GameObject chockEffect;
    [SerializeField]
    GameObject slimePiece;
    [SerializeField]
    GameObject bubblePiece;

    [Header("BeingHit")]
    bool isBeingHit;
    float beingHitDuration;
    float beingHitBaseDuration = .2f;
    float iFramesDuration;
    float iFramesBaseDuration = 1f;

    [Header("Upgrades")]
    public bool hasDash;
    public bool hasWalljump;
    public bool hasFastFall;
    public bool hasPickup;
    [SerializeField]
    bool hasSpeedyWalljump;
    public bool hasAttack;
    public bool hasPowerfulAttack;
    public int maxJumps;
    [SerializeField]
    public bool hasEnchantedAttack;
    public bool hasBubble;

    [Header("Arcade")]
    public float runTime;
    public float scoreboard;
    public float scoreForTime;
    public float roomsCleared;
    public float difficulty; //2 = easy, 3 = normal, 4 = hard, 6 = pro;
    public int roomsTillUpgrade = 2;

    public GameObject playerTextPopUp;
    [SerializeField]
    float messageDelay;

    [Header("UI")]
    [SerializeField]
    GameObject healthBar;
    [SerializeField]
    GameObject energyBar;
    [SerializeField]
    GameObject healthText;
    [SerializeField]
    GameObject energyText;
    [SerializeField]
    GameObject roomText;
    [SerializeField]
    GameObject scoreText;
    [SerializeField]
    GameObject timeText;
    public List<String> trickMessages = new List<String>();
    [SerializeField]
    GameObject EndGameMenu;


    [Header("Status")]
    [SerializeField]
    public int maxHealth;
    [SerializeField]
    public int damage;
    public int defense;
    public int currentHealth;
    public int coins;
    public float maxEnergy = 3;
    public float currentEnergy = 3;
    float energyRechargeTime;
    public float baseEnergyRechargeTime = 1f;
    bool energyPunishment;
    bool isRechargingEnergy;

    [Header("Audio")]
    [SerializeField]
    GameObject sfxPlayer;
    [SerializeField]
    AudioClip attackClip;
    [SerializeField]
    AudioClip pickupClip;
    [SerializeField]
    AudioClip throwClip;
    [SerializeField]
    AudioClip getHurtClip;
    [SerializeField]
    AudioClip landClip;
    bool landPlayed = true;
    [SerializeField]
    AudioClip waterClip;
    [SerializeField]
    AudioClip popBubbleClip;

    [SerializeField]
    AudioClip dashClip;
    private bool isOnWater;
    public int targetframerate;
    [SerializeField]
    ScoreManager scoreManager;

    private void Awake()
    {

        QualitySettings.vSyncCount = 0;  // VSync must be disabled


    }
    // Start is called before the first frame update
    void Start()
    {
        roomsCleared = 0;
        scoreboard = 0;
        //runtime é baseado na dificuldade
        //runTime = 120;
        currentHealth = maxHealth;
        rb = this.GetComponent<Rigidbody2D>();
        sr = this.GetComponent<SpriteRenderer>();
        an = this.GetComponent<Animator>();
        trailRenderer = trail.GetComponent<TrailRenderer>();
        currentJumps = maxJumps;
        moveSpeed = baseMoveSpeed;
        canWalljump = false;
        walljumpingTimer = walljumpingDuration;
        // upgrades

        //descomentar dps
        //hasWalljump = false;
        //hasFastFall = false;
        //hasDash = false;
        //hasPickup = false;
        //hasAttack = false;
        //hasPowerfulAttack = false;
        //hasEnchantedAttack = false;
        //hasBubble = false;

        //always true
        hasSpeedyWalljump = true;

    }

    // Update is called once per frame
    private void Update()
    {
        messageDelay -= Time.fixedDeltaTime;
        if (trickMessages.Count > 0 && messageDelay <= 0)
        {
            playerTextPopUp.GetComponentInChildren<TextMeshPro>().text = trickMessages[0];
            Instantiate(playerTextPopUp, transform.position, Quaternion.identity, null);
            trickMessages.RemoveAt(0);
            messageDelay = 1f;
        }
        Application.targetFrameRate = targetframerate;
        if (scoreForTime >= 10000)
        {
            scoreForTime -= 10000;
            var bonusTime = 100 - (difficulty * 10) - (roomsCleared);
            if (bonusTime < 10)
            {
                bonusTime = 10;
            }
            runTime += bonusTime;

            trickMessages.Add("BONUS TIME!");
            trickMessages.Add("+" + bonusTime + "</color> seconds");
        }
        //UI Controll
        //healthBar.GetComponent<Image>().fillAmount = (float)currentHealth / (float)maxHealth;
        //energyBar.GetComponent<Image>().fillAmount = (float)currentEnergy / (float)maxEnergy;
        if (currentHealth > maxHealth / 2)
        {

            healthText.GetComponent<TextMeshProUGUI>().text = "<color=#FFFFFF>" + currentHealth + "/" + maxHealth;
        }
        else
        {

            if (currentHealth < maxHealth / 3)
            {

                healthText.GetComponent<TextMeshProUGUI>().text = "<color=#FF0000>" + currentHealth + "/" + maxHealth;
            }
            else
            {

                healthText.GetComponent<TextMeshProUGUI>().text = "<color=#FFFF00>" + currentHealth + "/" + maxHealth;
            }
        }
        //energyText.GetComponent<TextMeshProUGUI>().text = Math.Truncate(currentEnergy).ToString("F0") + "/" + maxEnergy;
        roomText.GetComponent<TextMeshProUGUI>().text = "-ROOMS-<br><size=110%><color=#00FFFF>" + roomsCleared.ToString();
        scoreText.GetComponent<TextMeshProUGUI>().text = "-SCORE-<br><size=110%><color=#FFFF00>" + scoreboard.ToString();
        if (runTime >= 60)
        {

            timeText.GetComponent<TextMeshProUGUI>().text = "Time<br><size=300%><color=#FFFFFF>" + Math.Truncate(runTime).ToString("F0");
        }
        else
        {
            if (runTime < 20)
            {

                timeText.GetComponent<TextMeshProUGUI>().text = "Time<br><size=300%><color=#FF0000>" + Math.Truncate(runTime).ToString("F0");
            }
            else
            {

                timeText.GetComponent<TextMeshProUGUI>().text = "Time<br><size=300%><color=#FFFF00>" + Math.Truncate(runTime).ToString("F0");
            }
        }
        switch (difficulty)
        {
            case 2:
                timeText.GetComponent<TextMeshProUGUI>().text += "<br><size=90%><color=#FFFFFFAA>(Easy)<color=#FFFFFFAA>";
                break;
            case 3:
                timeText.GetComponent<TextMeshProUGUI>().text += "<br><size=90%><color=#FFFFFFAA>(Normal)<color=#FFFFFFAA>";
                break;
            case 4:
                timeText.GetComponent<TextMeshProUGUI>().text += "<br><size=90%><color=#FFFFFFAA>(Hard)<color=#FFFFFFAA>";
                break;
            case 6:
                timeText.GetComponent<TextMeshProUGUI>().text += "<br><size=90%><color=#FFFFFFAA>(Hardest)<color=#FFFFFFAA>";
                break;

        }
        if (roomsCleared > 0)
        {
            runTime -= Time.deltaTime;
        }
        //quando acabar o tempo
        if (runTime <= 0)
        {

            EndGameRoutine();
        }
    }

    private void EndGameRoutine()
    {
        gameStateManager.GetComponent<GameStateScript>().allowPause = false;
        UpdateScoreManager();
        EndGameMenu.SetActive(true);
        Destroy(gameObject);
    }



    private void FixedUpdate()
    {
        if (isOnWater && !isFastFalling)
        {
            if (rb.velocity.y <= -5)
            {

                rb.velocity = new Vector3(rb.velocity.x, -5);
            }
        }
        //if (currentEnergy < 1)
        //{
        //    energyBar.GetComponent<Image>().color = Color.red;
        //    if (!energyPunishment)
        //    {
        //        energyPunishment = true;
        //        energyRechargeTime = baseEnergyRechargeTime * 2;
        //    }
        //}
        //else
        //{
        //    energyBar.GetComponent<Image>().color = new Color(0.26f, .26f, .98f, 1f);
        //}
        //
        //if (currentEnergy < maxEnergy)
        //{
        //    energyRechargeTime -= Time.fixedDeltaTime;
        //}
        //if (energyRechargeTime <= 0)
        //{
        //    isRechargingEnergy = true;
        //}
        //if (isRechargingEnergy)
        //{
        //    RechargeEnergyCommon(energyPunishment);
        //}
        //if (currentEnergy >= maxEnergy)
        //{
        //    isRechargingEnergy = false;
        //    currentEnergy = maxEnergy;
        //
        //}

        bubbleCooldown -= Time.fixedDeltaTime;
        if (hasBubble && bubbleCooldown <= 0)
        {
            bubbleIsUp = true;
        }

        bubbleGameobject.SetActive(bubbleIsUp);

        if (hasEnchantedAttack)
        {
            swordBeamCooldown -= Time.fixedDeltaTime;
        }
        fastFallingCooldown -= Time.fixedDeltaTime;
        if (fastFallingCooldown <= 0)
        {
            if (hasFastFall)
            {
                if (!canFastFall)
                {
                    Instantiate(rechargeFall, transform.position, Quaternion.identity, transform);
                }
                canFastFall = true;
            }
        }

        if (hasEnchantedAttack)
        {
            if (swordBeamCooldown <= 0)
            {
                beamRecharged.SetActive(true);
            }
            else
            {
                beamRecharged.SetActive(false);
            }
        }

        if (rb.velocity.y >= -10f)

        {
            isFastFalling = false;
        }
        if (currentHealth <= 0)
        {
            EndGameRoutine();
            ExplodeParticles(slimePiece);
        }
        if (isBeingHit)
        {
            beingHitDuration -= Time.fixedDeltaTime;
            if (beingHitDuration <= 0)
            {
                isBeingHit = false;
            }
        }
        if (!isBeingHit && beingHitDuration != beingHitBaseDuration)
        {
            beingHitDuration = beingHitBaseDuration;
        }

        if (hasAttack)
        {
            if (!backSword.activeSelf)
                backSword.SetActive(true);
        }
        else
        {
            if (backSword.activeSelf)
                backSword.SetActive(false);
        }
        if (rb.velocity.y < -1f)
        {
            isFalling = true;
            if (isFlipped)
                eyes.transform.position = transform.position - new Vector3(.1f, .08f);
            else
                eyes.transform.position = transform.position - new Vector3(-.1f, .08f);
        }
        else if (rb.velocity.y > 1f)
        {
            if (isFlipped)
                eyes.transform.position = transform.position - new Vector3(.1f, -.08f);
            else
            {
                eyes.transform.position = transform.position - new Vector3(-.1f, -.08f);
            }
        }
        else
        {
            isFalling = false;
            if (isFlipped)
                eyes.transform.position = transform.position - new Vector3(.1f, 0);
            else
            {
                eyes.transform.position = transform.position - new Vector3(-.1f, 0);
            }
        }
        if (Input.GetKey(KeyCode.UpArrow))
        {
            if (isFlipped)
                eyes.transform.position = transform.position - new Vector3(.1f, -.1f);
            else
                eyes.transform.position = transform.position - new Vector3(-.1f, -.1f);
        }



        if (isDashing)
        {

            dashDuration -= Time.fixedDeltaTime;
            trailRenderer.emitting = true;
        }

        if (dashDuration <= 0 && isGrounded)
        {
            isDashing = false;
            dashDuration = maxDashDuration;
        }
        if (currentJumps == maxJumps && !isDashing)
        {
            if (!isWalljumping && rb.velocity.y >= -14f)
                trailRenderer.emitting = false;
            moveSpeed = baseMoveSpeed;
        }
        if (isGrounded)
        {
            //logica para som ao tocar o chão
            if (!landPlayed)
            {

                var source = Instantiate(sfxPlayer);
                source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(0.85f, 1.15f);
                source.GetComponent<AudioSource>().PlayOneShot(landClip, 0.5f * PlayerPrefs.GetFloat("SFXVolume", 1));
                landPlayed = true;
            }
            fastFallingCooldown = 0;
            an.SetBool("isJumping", false);

        }
        if (rb.velocity.x == Vector2.zero.x)
        {
            an.SetBool("isMoving", false);
        }
        if (rb.velocity.x > 0.1f || rb.velocity.x < -0.1f)
        {
            an.SetBool("isMoving", true);
        }
        if (!isGrounded)
        {
            landPlayed = false;
            an.SetBool("isJumping", true);
        }
        an.SetFloat("vSpeed", rb.velocity.y);

        //se não estiver pausado
        if (!gameStateManager.GetComponent<GameStateScript>().isPaused)
        {
            //fastall
            if (rb.velocity.y <= 0)
            {
                //velocidade limite antes de fastfall
                if (rb.velocity.y > -12)
                {
                    rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * 1.25f);
                }
            }
            //attackcooldown
            if (attackCooldown < baseAttackCooldown)
            {
                attackCooldown += Time.fixedDeltaTime;
            }
            if (iFramesDuration > 0)
            {
                iFramesDuration -= Time.fixedDeltaTime;
            }
            else
            {
                sr.color = Color.white;
            }
        }
    }



    void LateUpdate()
    {
        if (!gameStateManager.GetComponent<GameStateScript>().isPaused)
        {

            if (Input.GetKeyDown(KeyCode.Y) && currentJumps >= 0)
            {
                currentHealth++;
            }
            if (!isBeingHit)
            {
                if (!isWalljumping)
                {
                    if (!isDashing && rb.velocity.y >= -14f)
                    {
                        trailRenderer.emitting = false;
                    }
                    if (Input.GetAxisRaw("Horizontal") > 0)
                    {
                        smokeInterval -= Time.fixedDeltaTime;
                        if (smokeInterval <= 0 && isGrounded)
                        {
                            LandSmoke(Vector2.zero, new Vector3(0, .30f), .7f);
                            smokeInterval = .1f;
                        }
                        rb.velocity = new Vector2(moveSpeed, rb.velocity.y);
                        if (attackCooldown >= baseAttackCooldown)
                        {
                            transform.rotation = new Quaternion(0, 0, 0, 0);
                            isFlipped = false;
                        }
                    }
                    else if (Input.GetAxisRaw("Horizontal") < 0)
                    {
                        smokeInterval -= Time.fixedDeltaTime;
                        if (smokeInterval <= 0 && isGrounded)
                        {
                            LandSmoke(Vector2.zero, new Vector3(0, .30f), .7f);
                            smokeInterval = .1f;
                        }
                        rb.velocity = new Vector2(-moveSpeed, rb.velocity.y);
                        if (attackCooldown >= baseAttackCooldown)
                        {
                            transform.rotation = new Quaternion(0, 180, 0, 0);
                            isFlipped = true;
                        }
                    }
                    else
                    {

                        rb.velocity = new Vector2(0, rb.velocity.y);
                    }
                }
                else
                {
                    if (!isFlipped)
                    {
                        if (!walljumpingRight)
                        {

                            LandSmoke(new Vector2(-2, 4), new Vector3(-0.25f, 0.30f, 0), 1f, starEG);
                            LandSmoke(new Vector2(-2, 1), new Vector3(-0.25f, 0.30f, 0), 1.5f, starEG);
                            var jumpIndicatorInstance = Instantiate(wallJumpIndicator, transform.position - new Vector3(-.20f, 0), Quaternion.identity, null);
                            walljumpingLeft = true;
                            rb.velocity = new Vector2(-moveSpeed, rb.velocity.y);
                            transform.rotation = new Quaternion(0, 180, 0, 0);
                            isFlipped = true;
                        }

                    }
                    else
                    {
                        if (!walljumpingLeft)
                        {
                            LandSmoke(new Vector2(2, 4), new Vector3(0.25f, 0.30f, 0), 1f, starEG);
                            LandSmoke(new Vector2(2, 1), new Vector3(0.25f, 0.30f, 0), 1.5f, starEG);
                            var jumpIndicatorInstance = Instantiate(wallJumpIndicator, transform.position - new Vector3(.20f, 0), Quaternion.identity, null);
                            walljumpingRight = true;
                            rb.velocity = new Vector2(moveSpeed, rb.velocity.y);
                            transform.rotation = new Quaternion(0, 0, 0, 0);
                            isFlipped = false;
                        }

                    }
                }
            }
            if (isWalljumping)
            {
                trailRenderer.emitting = true;
                walljumpingTimer -= Time.fixedDeltaTime;
                if (walljumpingTimer <= 0)
                {
                    ResetWalljump();
                }
            }


            if (!isGrounded && canWalljump && hasWalljump && Input.GetAxisRaw("Horizontal") != 0)
            {
                if (Input.GetKeyDown(KeyCode.C) && currentJumps >= 0)
                {

                    RechargeJumps(0);
                    walljumpingTimer = walljumpingDuration;
                    ResetWalljump();
                    isWalljumping = true;
                    rb.velocity = Vector2.up * jumpForce;
                    ConsumeJumps();
                }

            }
            else
            {
                if (Input.GetKeyDown(KeyCode.C) && currentJumps > 0)
                {
                    if (!isGrounded)
                    {
                        var jumpIndicatorInstance = Instantiate(jumpIndicator, transform.position - new Vector3(0, .16f), Quaternion.identity, null);
                    }
                    ConsumeJumps();
                    rb.velocity = Vector2.up * jumpForce;
                }
            }



            if (Input.GetKeyUp(KeyCode.C) && rb.velocity.y > 0)
            {

                rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * 0.35f);
            }





            if (hasFastFall && !isGrounded && Input.GetKeyDown(KeyCode.DownArrow) && canFastFall)
            {
                trailRenderer.emitting = true;
                rb.velocity = new Vector2(rb.velocity.x, -20);
                fastFallingCooldown = baseFastFallingCooldown;
                canFastFall = false;
                isFastFalling = true;
            }

            if (Input.GetKeyDown(KeyCode.Z) && !isDashing && hasDash && !isWalljumping && currentEnergy >= 1 && rb.velocity.x != 0)
            {
                var source = Instantiate(sfxPlayer);
                source.GetComponent<AudioSource>().pitch = 2f;
                source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(0.85f, 1.15f);
                source.GetComponent<AudioSource>().PlayOneShot(dashClip, 1 * PlayerPrefs.GetFloat("SFXVolume", 1));
                jumpWaveInterval = 0;
                moveSpeed *= dashSpeed;
                isDashing = true;
                // ConsumeEnergy();
            }

            if (Input.GetKeyDown(KeyCode.X) && attackCooldown >= baseAttackCooldown)
            {
                if (pickedupObject != null)
                {

                    //som ao jogar throw

                    var source = Instantiate(sfxPlayer);
                    source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(0.85f, 1.15f);
                    source.GetComponent<AudioSource>().PlayOneShot(throwClip, 1 * PlayerPrefs.GetFloat("SFXVolume", 1));
                    thrownObject = Instantiate(pickedupObject.GetComponent<PickupableManager>().thrownBlock, throwPosition.transform.position, Quaternion.identity, transform.parent);
                    thrownObject.GetComponent<SpriteRenderer>().sprite = pickedupObject.GetComponent<SpriteRenderer>().sprite;
                    thrownObject.GetComponent<ProjectileManager>().cratePiece = pickedupObject.GetComponent<PickupableManager>().particleEffect;
                    thrownObject.GetComponent<ProjectileManager>().damage += damage;
                    Destroy(pickedupObject);
                    thrownObject.transform.parent = null;
                    if (!isFlipped)
                    {
                        thrownObject.GetComponent<Rigidbody2D>().velocity = new Vector2(throwSpeed, 0);
                    }
                    else
                    {
                        thrownObject.GetComponent<Rigidbody2D>().velocity = new Vector2(-throwSpeed, 0);
                        thrownObject.GetComponent<SpriteRenderer>().flipX = true;
                    }
                }
                else if (canPickup && hasPickup && nearbyObject != null)
                {
                    if (pickedupObject == null)
                    {
                        //som ao pegar pickup
                        var source = Instantiate(sfxPlayer);
                        source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(0.85f, 1.15f);
                        source.GetComponent<AudioSource>().PlayOneShot(pickupClip, 1 * PlayerPrefs.GetFloat("SFXVolume", 1));
                        pickedupObject = Instantiate(nearbyObject.GetComponent<PickupableManager>().pickupBlock, pickedupObjectPosition.transform.position, Quaternion.identity, transform);
                        Destroy(pickedupObject.GetComponent<Rigidbody2D>());
                        Destroy(nearbyObject);

                    }
                }
                else
                {
                    if (hasAttack && attackCooldown >= baseAttackCooldown && currentEnergy >= 1)
                    {
                        //som ao atacar attack
                        var source = Instantiate(sfxPlayer);
                        source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(0.85f, 1.15f);
                        source.GetComponent<AudioSource>().PlayOneShot(attackClip, 1 * PlayerPrefs.GetFloat("SFXVolume", 1));
                        backSword.GetComponent<SpriteRenderer>().color = Color.clear;
                        if (Input.GetKey(KeyCode.UpArrow))
                        {
                            if (hasPowerfulAttack)
                            {
                                Instantiate(attackPrefab2, attackUpPosition.transform.position, attackUpPosition.transform.rotation, transform);
                            }

                            else
                            {
                                Instantiate(attackPrefab, attackUpPosition.transform.position, attackUpPosition.transform.rotation, transform);
                            }
                        }
                        else
                        {
                            if (hasPowerfulAttack)
                            {
                                Instantiate(attackPrefab2, attackPosition.transform.position, Quaternion.identity, transform).transform.rotation = transform.rotation;
                            }

                            else
                            {
                                Instantiate(attackPrefab, attackPosition.transform.position, Quaternion.identity, transform).transform.rotation = transform.rotation;
                            }

                        }

                        if (hasEnchantedAttack && swordBeamCooldown <= 0)
                        {
                            if (Input.GetKey(KeyCode.UpArrow))
                            {

                                if (!isFlipped)
                                {
                                    var swordBeamInstance = Instantiate(swordBeamUp, attackUpPosition.transform.position, Quaternion.Euler(0, 0, 90f), transform.parent);
                                    swordBeamInstance.transform.parent = null;
                                    swordBeamInstance.GetComponent<Rigidbody2D>().velocity = new Vector2(0, throwSpeed);
                                }
                                else
                                {
                                    var swordBeamInstance = Instantiate(swordBeamUp, attackUpPosition.transform.position, Quaternion.Euler(0, 0, -90f), transform.parent);
                                    swordBeamInstance.transform.parent = null;
                                    swordBeamInstance.GetComponent<Rigidbody2D>().velocity = new Vector2(0, throwSpeed);
                                    swordBeamInstance.GetComponent<SpriteRenderer>().flipX = true;
                                }
                            }
                            else
                            {
                                var swordBeamInstance = Instantiate(swordBeam, throwPosition.transform.position, Quaternion.identity, transform.parent);
                                swordBeamInstance.transform.parent = null;
                                if (!isFlipped)
                                {
                                    swordBeamInstance.GetComponent<Rigidbody2D>().velocity = new Vector2(throwSpeed, 0);
                                }
                                else
                                {
                                    swordBeamInstance.GetComponent<Rigidbody2D>().velocity = new Vector2(-throwSpeed, 0);
                                    swordBeamInstance.GetComponent<SpriteRenderer>().flipX = true;
                                }
                            }

                            swordBeamCooldown = baseSwordBeamCooldown;
                        }
                        attackCooldown = 0;
                        //ConsumeEnergy();
                    }
                }

            }


            if (attackCooldown >= baseAttackCooldown)
            {

                backSword.GetComponent<SpriteRenderer>().color = Color.white;
            }
        }



    }

    public void RechargeJumps(int value)
    {
        currentJumps = maxJumps + value;
    }
    public void OnWater(bool value)
    {

        var source = Instantiate(sfxPlayer);
        source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(0.65f, 0.75f);
        if (value)
        {

            source.GetComponent<AudioSource>().PlayOneShot(waterClip, 0.1f * PlayerPrefs.GetFloat("SFXVolume", 1));
            isOnWater = value;
            rb.drag = 1.5f;
            rb.velocity = rb.velocity * 0.2f;
            rb.gravityScale = 0.3f;
        }
        else
        {
            if (!source.GetComponent<AudioSource>().isPlaying)
            {
                source.GetComponent<AudioSource>().PlayOneShot(waterClip, 0.1f * PlayerPrefs.GetFloat("SFXVolume", 1));
            }
            rb.drag = 0;
            isOnWater = value;
            rb.gravityScale = 1f;
        }

    }
    public void ConsumeJumps()
    {

        var source = Instantiate(sfxPlayer);
        source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(1.95f, 2.05f);
        source.GetComponent<AudioSource>().PlayOneShot(landClip, 0.4f * PlayerPrefs.GetFloat("SFXVolume", 1));
        currentJumps--;
    }

    public void DashingToggle(bool value)
    {
        isDashing = value;
    }

    public void Walljumpable(bool value)
    {
        canWalljump = value;
        if (!hasSpeedyWalljump)
        {
            moveSpeed = baseMoveSpeed;
            isDashing = false;
            dashDuration = maxDashDuration;
        }
    }

    public void isGroundedSet(bool value, bool emitSmoke = true)
    {

        if (emitSmoke)
        {
            if (value)
            {
                LandSmoke(new Vector2(2, 0), new Vector3(0, 0.30f, 0), 1.2f);
                LandSmoke(new Vector2(-2, 0), new Vector3(0, 0.30f, 0), 1.2f);
            }
        }




        isGrounded = value;


    }
    public void ResetWalljump()
    {
        isWalljumping = false;
        walljumpingRight = false;
        walljumpingLeft = false;
        walljumpingTimer = walljumpingDuration;
    }

    public void Pickupable(bool value, GameObject gameObject = null)
    {

        canPickup = value;
        nearbyObject = gameObject;
    }

    public void LandSmoke(Vector2 velocity, Vector3 position, float size, Sprite graphic = null)
    {
        if (graphic == null)
        {
            if (isOnWater)
            {

                graphic = bubbleEG;
            }
            else
            {

                graphic = smokeEG;
            }
        }
        var smoke = Instantiate(landSmoke, transform.position - position, Quaternion.identity, extraStuff.transform);
        smoke.GetComponent<Rigidbody2D>().velocity = velocity;
        smoke.GetComponentInChildren<SpriteRenderer>().sprite = graphic;
        smoke.transform.localScale = new Vector3(size, size);

    }
    public void GrantPower(int id)
    {
        Instantiate(powerUp, transform.position, Quaternion.identity, transform);
        switch (id)
        {
            case 1:
                {
                    hasDash = true;
                    break;
                }
            case 2:
                {
                    hasAttack = true;
                    break;
                }
            case 3:
                {
                    hasFastFall = true;
                    break;
                }
            case 4:
                {
                    hasPickup = true;
                    break;
                }
            case 5:
                {
                    hasWalljump = true;
                    break;
                }
            case 6:
                {
                    maxJumps++;
                    currentJumps++;
                    break;
                }
            case 7:
                {
                    hasPowerfulAttack = true;
                    hasAttack = true;
                    damage++;
                    break;
                }
            case 8:
                {
                    maxJumps = 3;
                    currentJumps = maxJumps;
                    break;
                }
            case 9:
                {
                    hasEnchantedAttack = true;
                    hasPowerfulAttack = true;
                    hasAttack = true;
                    break;
                }
            case 10:
                {
                    hasBubble = true;
                    bubbleIsUp = true;
                    break;
                }
            case 11:
                {
                    maxHealth += 4;
                    currentHealth += 4;
                    break;
                }
            case 12:
                {
                    baseAttackCooldown = .3f;
                    break;
                }
            case 13:
                {
                    defense += 1;
                    break;
                }
            case 14:
                {
                    damage++;
                    break;
                }
        }

    }
    public void Takedamage(int value)
    {
        if (iFramesDuration <= 0)
        {

            isBeingHit = true;
            if (!bubbleIsUp)
            {
                //som ao tomar dano machucar hurt
                var source = Instantiate(sfxPlayer);
                source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(0.85f, 1.15f);
                source.GetComponent<AudioSource>().PlayOneShot(getHurtClip, 1 * PlayerPrefs.GetFloat("SFXVolume", 1));

                Instantiate(chockEffect, transform.position, Quaternion.identity, transform);
                if (isFlipped)
                {

                    rb.velocity = new Vector2(.6f, .7f) * jumpForce;
                }
                else
                {

                    rb.velocity = new Vector2(-.6f, .7f) * jumpForce;
                }
                //reduzir vida
                if(value - defense <= 0)
                {
                    value = 1;
                    currentHealth = currentHealth - 1;
                }
                else
                {
                    currentHealth = currentHealth - (value - defense);
                }
                ExplodeParticles(slimePiece);
            }
            else
            {
                //som diferente ao tomar dano em bolha
                var source = Instantiate(sfxPlayer);
                source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(0.55f, 0.65f);
                source.GetComponent<AudioSource>().PlayOneShot(getHurtClip, 0.6f * PlayerPrefs.GetFloat("SFXVolume", 1));
                var bigger = Instantiate(chockEffect, transform.position, Quaternion.identity, transform);
                bigger.transform.localScale = bigger.transform.localScale * 1.5f;
                bubbleCooldown = baseBubbleCooldown;
                ExplodeParticles(bubblePiece);
                bubbleIsUp = false;
            }
            //knockback
            //setar sprite pra ficar transparente durante iframes
            sr.color = new Color(1, 1, 1, .5f);
            //iframes
            iFramesDuration = iFramesBaseDuration;

        }


    }

    public void ExplodeParticles(GameObject particle)
    {
        Instantiate(particle, transform.position, Quaternion.identity, null);
        Instantiate(particle, transform.position, Quaternion.identity, null);
        Instantiate(particle, transform.position, Quaternion.identity, null);
        Instantiate(particle, transform.position, Quaternion.identity, null);
        Instantiate(particle, transform.position, Quaternion.identity, null);
    }

    public void ConsumeEnergy()
    {
        isRechargingEnergy = false;
        energyPunishment = false;
        energyRechargeTime = baseEnergyRechargeTime;
        currentEnergy--;
    }

    public void RechargeEnergy()
    {
        if (currentEnergy < maxEnergy)
        {
            currentEnergy++;
        }
    }
    public void RechargeEnergyCommon(bool punishment)
    {
        if (currentEnergy < maxEnergy)
        {
            if (punishment)
                currentEnergy = currentEnergy + (Time.fixedDeltaTime * 4);
            else
                currentEnergy = currentEnergy + (Time.fixedDeltaTime * 2);
        }
    }

    public bool GetUpgrades(int id)
    {
        switch (id)
        {
            case 1:
                {
                    return hasDash;
                }
            case 2:
                {
                    return hasAttack;
                }
            case 3:
                {
                    return hasFastFall;
                }
            case 4:
                {
                    return hasPickup;
                }
            case 5:
                {
                    return hasPowerfulAttack;
                }
            case 6:
                {
                    return hasWalljump;
                }
            case 7:
                {
                    if (maxJumps == 2)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            case 8:
                {
                    if (maxJumps == 3)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            case 9:
                {
                    return hasEnchantedAttack;
                }
            case 10:
                {
                    return hasBubble;
                }
            case 11:
                {
                    if (baseAttackCooldown <= .3f)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            default:
                {
                    return false;
                }
        }
    }
    public void UpdateScoreManager()
    {
        scoreManager.roomScore = Convert.ToInt32(roomsCleared);
        scoreManager.pointScore = Convert.ToInt32(scoreboard);
    }
}
