using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileManager : MonoBehaviour
{
    [SerializeField]
    GameObject landSmoke;
    [SerializeField]
    public GameObject cratePiece;
    [SerializeField]
    Sprite smokeEG;
    [SerializeField]
    public int damage;
    [SerializeField]
    bool isBeamSword;
    [SerializeField]
    GameObject backBeamSword;
    float backBeamInterval;
    [SerializeField]
    float baseBackBeamInterval;
    [SerializeField]
    GameObject sfxPlayer;
    [SerializeField]
    AudioClip destroyClip;
    bool onWater;

    // Start is called before the first frame update
    void Start()
    {
        damage += GameObject.Find("Player").GetComponent<PlayerMovement>().damage;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag != "Water")
        {

            if (collision.tag == "Enemy")
            {
                collision.gameObject.GetComponent<EnemyMovement>().Takedamage(damage);
            }
            if (!isBeamSword)
            {
                ExplodeCrate(Vector2.up * 2f, Vector3.zero, 2);
            }
            var source = Instantiate(sfxPlayer);
            source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(0.95f, 1.05f);
            source.GetComponent<AudioSource>().PlayOneShot(destroyClip, 0.4f * PlayerPrefs.GetFloat("SFXVolume", 1));
            Destroy(gameObject);
        }
        else
        {
            onWater = true;
        }
    }
    // Update is called once per frame
    void Update()
    {
        backBeamInterval -= Time.deltaTime;
        if (isBeamSword && backBeamInterval <= 0)
        {
            if (gameObject.GetComponent<SpriteRenderer>().flipX)
                Instantiate(backBeamSword, transform.position, transform.rotation, null).GetComponent<SpriteRenderer>().flipX = true;
            else
                Instantiate(backBeamSword, transform.position, transform.rotation, null).GetComponent<SpriteRenderer>().flipX = false;
            backBeamInterval = baseBackBeamInterval;
        }
    }
    public void ExplodeCrate(Vector2 velocity, Vector3 position, float size, Sprite graphic = null)
    {

        if (graphic == null)
        {
            graphic = smokeEG;
        }
        Instantiate(cratePiece, transform.position - position, Quaternion.identity, null);
        Instantiate(cratePiece, transform.position - position, Quaternion.identity, null);
        Instantiate(cratePiece, transform.position - position, Quaternion.identity, null);
        Instantiate(cratePiece, transform.position - position, Quaternion.identity, null);
        Instantiate(cratePiece, transform.position - position, Quaternion.identity, null);
        if (!onWater)
        {
            var smoke = Instantiate(landSmoke, transform.position - position, Quaternion.identity, null);
            smoke.GetComponent<Rigidbody2D>().velocity = velocity;
            smoke.GetComponentInChildren<SpriteRenderer>().sprite = graphic;
            smoke.transform.localScale = new Vector3(size, size);
        }

    }

}
