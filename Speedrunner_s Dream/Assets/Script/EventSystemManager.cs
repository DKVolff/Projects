using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;

public class EventSystemManager : MonoBehaviour
{
    [SerializeField]
    GameObject mainMenuObject;
    [SerializeField]
    GameObject optionsMenuObject;
    [SerializeField]
    GameObject confirmationMenuObject;
    [SerializeField]
    GameObject scoreBoardMenuObject;
    [SerializeField]
    GameObject mainMenu;
    [SerializeField]
    GameObject optionsMenu;
    [SerializeField]
    GameObject scoreBoardMenu;
    [SerializeField]
    GameObject confirmationMenu;
    [SerializeField]
    GameObject endgameMenu;
    [SerializeField]
    GameObject nameInputField;
    [SerializeField]
    GameObject storedObject;
    [SerializeField]
    GameObject sfxPlayer;
    [SerializeField]
    AudioClip clip;
    bool textSelected = false;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if(endgameMenu != null){
            if (endgameMenu.activeSelf == true)
            {
                if (!textSelected)
                {
                    EventSystem.current.SetSelectedGameObject(nameInputField);
                    textSelected = true;
                }
            }
        }


        if (storedObject != EventSystem.current.currentSelectedGameObject)
        {
            if (EventSystem.current.currentSelectedGameObject != null)
            {
                PlaySoundEffect();
            }
            storedObject = EventSystem.current.currentSelectedGameObject;
        }


        if (EventSystem.current.currentSelectedGameObject == null && optionsMenu.activeSelf)
        {
            EventSystem.current.SetSelectedGameObject(optionsMenuObject);
        }
        if (confirmationMenu != null)
        {
            if (EventSystem.current.currentSelectedGameObject == null && confirmationMenu.activeSelf)
            {
                EventSystem.current.SetSelectedGameObject(confirmationMenuObject);
            }
        }
        if (EventSystem.current.currentSelectedGameObject == null && mainMenu.activeSelf)
        {
            EventSystem.current.SetSelectedGameObject(mainMenuObject);
        }
        if (EventSystem.current.currentSelectedGameObject == null && scoreBoardMenu.activeSelf)
        {
            EventSystem.current.SetSelectedGameObject(scoreBoardMenuObject);
        }

    }
    private void PlaySoundEffect()
    {
        var source = Instantiate(sfxPlayer);
        source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(1.3f, 1.4f);
        source.GetComponent<AudioSource>().PlayOneShot(clip, 0.3f * PlayerPrefs.GetFloat("SFXVolume", 1));
    }
}
