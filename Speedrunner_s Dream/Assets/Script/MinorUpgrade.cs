using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MinorUpgrade : MonoBehaviour
{
    [SerializeField]
    GameObject scorePopUpPrefab;
    [SerializeField]
    GameObject particleSpawn;
    [SerializeField]
    float pointYield;
    [SerializeField]
    bool isFixedValue;
    bool scoreGranted;
    [SerializeField]
    GameObject sfxPlayer;
    [SerializeField]
    AudioClip clip;
    [SerializeField]
    bool isCoin;
    [SerializeField]
    bool isSecret;
    [SerializeField]
    string msgText;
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
        if (collision.tag == "Player" && !scoreGranted)
        {
            float scoreValue = 0;
            if (!isFixedValue)
                scoreValue = pointYield * collision.GetComponent<PlayerMovement>().difficulty;
            else
                scoreValue = pointYield;
            collision.GetComponent<PlayerMovement>().scoreboard += scoreValue;
            collision.GetComponent<PlayerMovement>().scoreForTime += scoreValue;
            scorePopUpPrefab.GetComponentInChildren<TextMeshPro>().text = scoreValue.ToString();
            Instantiate(scorePopUpPrefab, transform.position, Quaternion.identity, null);
            Instantiate(particleSpawn, transform.position, Quaternion.identity, null);
            var source = Instantiate(sfxPlayer);
            source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(0.95f, 1.05f);
            if (!isCoin)
            {
                if (isSecret)
                {

                    source.GetComponent<AudioSource>().PlayOneShot(clip, 0.35f * PlayerPrefs.GetFloat("SFXVolume", 1));
                    //collision.GetComponent<PlayerMovement>().playerTextPopUp.GetComponentInChildren<TextMeshPro>().text = msgText;
                    var newMessage = collision.GetComponent<PlayerMovement>().playerTextPopUp;
                    collision.GetComponent<PlayerMovement>().trickMessages.Add(msgText);
                }
                else
                {
                    source.GetComponent<AudioSource>().PlayOneShot(clip, 0.65f * PlayerPrefs.GetFloat("SFXVolume", 1));
                }
          
            }
            else
            {

                
                source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(1.25f, 1.35f);
                source.GetComponent<AudioSource>().PlayOneShot(clip, 0.25f * PlayerPrefs.GetFloat("SFXVolume", 1));
                if (isSecret)
                {
                    //collision.GetComponent<PlayerMovement>().playerTextPopUp.GetComponentInChildren<TextMeshPro>().text = msgText;
                    var newMessage = collision.GetComponent<PlayerMovement>().playerTextPopUp;
                    collision.GetComponent<PlayerMovement>().trickMessages.Add(msgText);
                    Destroy(gameObject.transform.parent.parent.gameObject);
                    collision.GetComponent<PlayerMovement>().coins += 5;
                }
                else
                {
                    collision.GetComponent<PlayerMovement>().coins += (int)pointYield / 15;
                }
            }
            Destroy(gameObject.transform.parent.gameObject);
            scoreGranted = true;
        }
    }
}
