using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeManager : MonoBehaviour
{
    [SerializeField]
    int upgradeID;
    [SerializeField]
    string upgradeName;
    [SerializeField]
    string upgradeText;
    [SerializeField]
    GameObject upgradeCanvas;
    [SerializeField]
    GameObject sfxPlayer;
    [SerializeField]
    AudioClip clip;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame

    private void Update()
    {
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            var source = Instantiate(sfxPlayer);
            source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(1.45f, 1.55f);
            source.GetComponent<AudioSource>().PlayOneShot(clip,1 * PlayerPrefs.GetFloat("SFXVolume", 1));
            collision.GetComponent<PlayerMovement>().GrantPower(upgradeID);
            var text = Instantiate(upgradeCanvas, Vector3.zero, Quaternion.identity, null).transform.GetChild(0).GetChild(0);
            text.GetComponent<TextMeshProUGUI>().text = upgradeName;
            Destroy(gameObject.transform.parent.gameObject);
        }
    }
}
