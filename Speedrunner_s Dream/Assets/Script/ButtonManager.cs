using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ButtonManager : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField]
    Sprite pressedGraphic;
    [SerializeField]
    SpriteRenderer sr;
    [SerializeField]
    GameObject affectedObject;
    [SerializeField]
    bool isBeam;
    [SerializeField]
    bool isShop;
    [SerializeField]
    bool isHealth;
    [SerializeField]
    bool isTime;
    [SerializeField]
    bool isMaxHealth;
    [SerializeField]
    bool isDamage;
    [SerializeField]
    bool isDefense;
    public TextMeshPro shopText;
    [SerializeField]
    PlayerMovement player;
    [SerializeField]
    BoxCollider2D buttonCollider;
    [SerializeField]
    GameObject sfxPlayer;
    [SerializeField]
    AudioClip clip;
    [SerializeField]
    GameObject powerUp;

    [SerializeField]
    bool isPressed;
    void Start()
    {
        player = GameObject.Find("Player").GetComponent<PlayerMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isPressed)
        {
            buttonCollider.offset = new Vector2(buttonCollider.offset.x, -0.2f);
        }
        if (isHealth)
        {
            if (player.coins > 1)
            {

                if (player.currentHealth == player.maxHealth)
                {
                    shopText.text = "<color=#00CC00>Looking Good!<br><color=#FFFF00>-";
                }
                else
                {


                    shopText.text = "<color=#00CC00>HP Recovery!<br><color=#FFFF00>-";
                    if (player.coins >= (player.maxHealth - player.currentHealth) * 2)
                    {
                        shopText.text += (player.maxHealth - player.currentHealth) * 2 + "g <color=white>to<color=#00CC00> full!";

                    }
                    else
                    {
                        shopText.text += (int)player.coins + "g <color=white>for " + player.coins / 2 + "<color=#00CC00>HP!";

                    }
                }
            }
            else
            {
                shopText.text = "<color=#FF0000>out of order!<br><color=#FFFF00>";
            }
        }
        if (isTime)
        {
            if (player.coins > 4)
            {


                shopText.text = "<color=#00CC00>TIME!<br><color=#FFFF00>-" + player.coins + "g <color=white>for <color=#FFFF00>" + (player.coins / 5).ToString("F0") + "s";

            }
            else
            {
                shopText.text = "<color=#FF0000>out of order!<br><color=#FFFF00>";
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {

            if (isBeam && !isPressed)
            {
                sr.sprite = pressedGraphic;
                affectedObject.SetActive(false);
                var source = Instantiate(sfxPlayer);
                source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(0.95f, 1.05f);
                source.GetComponent<AudioSource>().PlayOneShot(clip, 0.35f * PlayerPrefs.GetFloat("SFXVolume", 1));
                isPressed = true;

            }
            if (isShop && !isPressed)
            {

                if (isHealth && player.coins >= 2)
                {
                    if (player.coins >= (player.maxHealth - player.currentHealth) * 2)
                    {
                        player.coins -= (player.maxHealth - player.currentHealth) * 2;
                        player.currentHealth = player.maxHealth;
                        sr.sprite = pressedGraphic;

                        Instantiate(powerUp, player.transform.position, Quaternion.identity,player.transform);
                        var source = Instantiate(sfxPlayer);
                        source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(0.95f, 1.05f);
                        source.GetComponent<AudioSource>().PlayOneShot(clip, 0.35f * PlayerPrefs.GetFloat("SFXVolume", 1));
                        isPressed = true;
                    }
                    else
                    {
                        player.currentHealth += (int)player.coins / 2;
                        player.coins = 0;
                        sr.sprite = pressedGraphic;

                        Instantiate(powerUp, player.transform.position, Quaternion.identity, player.transform);
                        var source = Instantiate(sfxPlayer);
                        source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(0.95f, 1.05f);
                        source.GetComponent<AudioSource>().PlayOneShot(clip, 0.35f * PlayerPrefs.GetFloat("SFXVolume", 1));
                        isPressed = true;
                    }
                }
                if (isTime && player.coins >= 5)
                {

                    player.runTime += player.coins / 5;
                    player.coins = 0;
                    sr.sprite = pressedGraphic;

                    Instantiate(powerUp, player.transform.position, Quaternion.identity, player.transform);
                    var source = Instantiate(sfxPlayer);
                    source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(0.95f, 1.05f);
                    source.GetComponent<AudioSource>().PlayOneShot(clip, 0.35f * PlayerPrefs.GetFloat("SFXVolume", 1));
                    isPressed = true;

                }
                if (isMaxHealth && player.coins >= 40)
                {
                    player.currentHealth += 4;
                    player.maxHealth += 4;
                    player.coins -= 40;
                    sr.sprite = pressedGraphic;

                    Instantiate(powerUp, player.transform.position, Quaternion.identity,player.transform);
                    var source = Instantiate(sfxPlayer);
                    source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(0.95f, 1.05f);
                    source.GetComponent<AudioSource>().PlayOneShot(clip, 0.35f * PlayerPrefs.GetFloat("SFXVolume", 1));
                    isPressed = true;
                }
                if (isDamage && player.coins >= 70)
                {
                    player.damage++;
                    player.coins -= 70;
                    sr.sprite = pressedGraphic;

                    Instantiate(powerUp, player.transform.position, Quaternion.identity,player.transform);
                    var source = Instantiate(sfxPlayer);
                    source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(0.95f, 1.05f);
                    source.GetComponent<AudioSource>().PlayOneShot(clip, 0.35f * PlayerPrefs.GetFloat("SFXVolume", 1));
                    isPressed = true;
                }
                if (isDefense && player.coins >= 100)
                {
                    player.defense++;
                    player.coins -= 100;
                    sr.sprite = pressedGraphic;

                    Instantiate(powerUp, player.transform.position, Quaternion.identity,player.transform);
                    var source = Instantiate(sfxPlayer);
                    source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(0.95f, 1.05f);
                    source.GetComponent<AudioSource>().PlayOneShot(clip, 0.35f * PlayerPrefs.GetFloat("SFXVolume", 1));
                    isPressed = true;
                }
            }
        }


    }
}
