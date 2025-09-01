using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField]
    GameObject fadeOutQuit;
    [SerializeField]
    GameObject fadeOutMenu;
    [SerializeField]
    GameObject fadeOutTutorial;
    [SerializeField]
    GameObject overCanvas;
    [SerializeField]
    GameObject underCanvas;
    [SerializeField]
    GameObject mainMenu;
    [SerializeField]
    GameObject optionsMenu;
    [SerializeField]
    GameObject scoreboardMenu;
    [SerializeField]
    GameObject confirmationMenu;
    [SerializeField]
    EventSystem eventSys;
    [SerializeField]
    TMP_Dropdown dropdown;
    [SerializeField]
    GameObject toggle;
    [SerializeField]
    GameObject playerOptions;
    [SerializeField]
    GameObject gameStateScript;
    [SerializeField]
    Slider bgmSlider;
    [SerializeField]
    Slider sfxSlider;
    [SerializeField]
    GameObject sfxPlayer;
    [SerializeField]
    AudioClip clip;
    [SerializeField]
    GameObject confirmButton;
    [SerializeField]
    ScoreManager scoreManager;
    [SerializeField]
    GameObject inputText;

    // [SerializeField]
    // GameObject noButton;
    void Start()
    {

        Application.targetFrameRate = 60;
    }

    // Update is called once per frame
    void Update()
    {

    }


    public void FadeOutQuit()
    {
        Instantiate(fadeOutQuit, overCanvas.transform);
    }
    public void FadeOutTutorial()
    {
        Instantiate(fadeOutTutorial, overCanvas.transform);
    }

    public void BackToMain()
    {
        optionsMenu.SetActive(false);
        if (scoreboardMenu != null)
            scoreboardMenu.SetActive(false);
        if (confirmationMenu != null)
            confirmationMenu.SetActive(false);
        mainMenu.SetActive(true);
        eventSys.SetSelectedGameObject(null);
    }

    public void SelectConfirmButton()
    {

        eventSys.SetSelectedGameObject(confirmButton);
        scoreManager.runnerName = inputText.GetComponent<TextMeshProUGUI>().text;
    }



    public void GoToOptions()
    {

        optionsMenu.SetActive(true);
        if (confirmationMenu != null)
            confirmationMenu.SetActive(false);
        mainMenu.SetActive(false);
        eventSys.SetSelectedGameObject(null);
    }
    public void GoToScoreboard()
    {

        scoreboardMenu.SetActive(true);
        if (confirmationMenu != null)
            confirmationMenu.SetActive(false);
        mainMenu.SetActive(false);
        optionsMenu.SetActive(false);
        eventSys.SetSelectedGameObject(null);
    }
    public void GoToConfirmation()
    {
        optionsMenu.SetActive(false);
        if (confirmationMenu != null)
            confirmationMenu.SetActive(true);
        mainMenu.SetActive(false);
        EventSystem.current.SetSelectedGameObject(null);
    }

    public void NoToMenu()
    {

        confirmationMenu.SetActive(false);
        mainMenu.SetActive(false);
        EventSystem.current.SetSelectedGameObject(null);
    }
    public void YesToMenu()
    {
        confirmationMenu.SetActive(false);
        mainMenu.SetActive(false);
        Instantiate(fadeOutMenu, overCanvas.transform);
        gameStateScript.GetComponent<GameStateScript>().isPaused = false;
        gameStateScript.GetComponent<GameStateScript>().allowPause = false;
    }

    public void ChangeResolution()
    {
        switch (dropdown.value)
        {

            case 0:

                PlaySoundEffect();
                PlayerPrefs.SetInt("dropDownValue", dropdown.value);
                PlayerPrefs.SetInt("resHeight", 720);
                PlayerPrefs.SetInt("resWidth", 1280);
                Screen.SetResolution(PlayerPrefs.GetInt("resWidth"), PlayerPrefs.GetInt("resHeight"), Screen.fullScreen);
                break;
            case 1:

                PlaySoundEffect();
                PlayerPrefs.SetInt("dropDownValue", dropdown.value);
                PlayerPrefs.SetInt("resHeight", 768);
                PlayerPrefs.SetInt("resWidth", 1280);
                Screen.SetResolution(PlayerPrefs.GetInt("resWidth"), PlayerPrefs.GetInt("resHeight"), Screen.fullScreen);
                break;
            case 2:

                PlaySoundEffect();
                PlayerPrefs.SetInt("dropDownValue", dropdown.value);
                PlayerPrefs.SetInt("resHeight", 768);
                PlayerPrefs.SetInt("resWidth", 1366);
                Screen.SetResolution(PlayerPrefs.GetInt("resWidth"), PlayerPrefs.GetInt("resHeight"), Screen.fullScreen);
                break;
            case 3:

                PlaySoundEffect();
                PlayerPrefs.SetInt("dropDownValue", dropdown.value);
                PlayerPrefs.SetInt("resHeight", 900);
                PlayerPrefs.SetInt("resWidth", 1600);
                Screen.SetResolution(PlayerPrefs.GetInt("resWidth"), PlayerPrefs.GetInt("resHeight"), Screen.fullScreen);
                break;
            case 4:

                PlaySoundEffect();
                PlayerPrefs.SetInt("dropDownValue", dropdown.value);
                PlayerPrefs.SetInt("resHeight", 1080);
                PlayerPrefs.SetInt("resWidth", 1920);
                Screen.SetResolution(PlayerPrefs.GetInt("resWidth"), PlayerPrefs.GetInt("resHeight"), Screen.fullScreen);
                break;
            default:

                PlaySoundEffect();
                PlayerPrefs.SetInt("dropDownValue", 4);
                PlayerPrefs.SetInt("resHeight", 1080);
                PlayerPrefs.SetInt("resWidth", 1920);
                Screen.SetResolution(PlayerPrefs.GetInt("resWidth"), PlayerPrefs.GetInt("resHeight"), Screen.fullScreen);
                break;
        }
    }

    public void ChangeSFXVolume()
    {
        PlayerPrefs.SetFloat("SFXVolume", sfxSlider.value);
    }

    public void ChangeBGMVolume()
    {
        PlayerPrefs.SetFloat("BGMVolume", bgmSlider.value);
    }

    public void ToggleWindowMode()
    {

    }
    private void PlaySoundEffect()
    {
        var source = Instantiate(sfxPlayer);
        source.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(1.95f, 2.05f);
        source.GetComponent<AudioSource>().PlayOneShot(clip, 0.4f * PlayerPrefs.GetFloat("SFXVolume", 1));
    }
}
