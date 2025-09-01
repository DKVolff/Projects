using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using static System.TimeZoneInfo;

public class GameStateScript : MonoBehaviour
{
    public bool isPaused;
    public bool allowPause;
    [SerializeField]
    GameObject pauseMain;
    [SerializeField]
    GameObject pauseMenu;
    [SerializeField]
    GameObject optionsMenu;
    [SerializeField]
    GameObject confirmationMenu;
    [SerializeField]
    GameObject optionsButton;
    [SerializeField]
    GameObject sfxPlayer;
    [SerializeField]
    AudioClip clip;

    public static float transitionTime;
    // Start is called before the first frame update
    void Start()
    {
        allowPause = true;
    }

    // Update is called once per frame
    void Update()
    {
        transitionTime -= Time.unscaledDeltaTime;
        if (DoorManager.transitioning)
        {
            Time.timeScale = 0;
            if (transitionTime < 0f)
            {
                DoorManager.transitioning = false;
            }
        }

        if (Input.GetKeyDown(KeyCode.Escape) && allowPause)
        {
            isPaused = !isPaused;
            if (!isPaused)
            {

                PlaySoundEffect(1.5f);
            }
            else
            {

                PlaySoundEffect(2f);
            }

            EventSystem.current.SetSelectedGameObject(optionsButton);

        }

        if (isPaused)
        {
            Time.timeScale = 0;
            pauseMain.SetActive(true);
            pauseMenu.SetActive(true);
        }
        else
        {
            pauseMain.SetActive(false);
            confirmationMenu.SetActive(false);
            optionsMenu.SetActive(false);
            if (!DoorManager.transitioning)
            {
                Time.timeScale = 1;
            }

        }
    }
    private void PlaySoundEffect(float pitch = 1)
    {
        var source = Instantiate(sfxPlayer);
        source.GetComponent<AudioSource>().pitch = pitch;
        source.GetComponent<AudioSource>().PlayOneShot(clip, 0.4f * PlayerPrefs.GetFloat("SFXVolume", 1));
    }
}
