using System;
using System.Collections;
using System.Collections.Generic;
using System.Resources;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerOptions : MonoBehaviour
{
    public int resHeight;
    public int resWidth;
    public int dropDownValue;
    public bool isWindow;
    [SerializeField]
    GameObject screenResDropDown;
    [SerializeField]
    GameObject isWindowObj;
    [SerializeField]
    GameObject mainMenuController;
    public Slider sfxVolume;
    public Slider bgmVolume;

    // Start is called before the first frame update
    void Awake()
    {

        screenResDropDown.GetComponent<TMP_Dropdown>().value = PlayerPrefs.GetInt("dropDownValue");
        sfxVolume.value = PlayerPrefs.GetFloat("SFXVolume", 1);
        bgmVolume.value = PlayerPrefs.GetFloat("BGMVolume", 1);

        try
        {

            mainMenuController.GetComponent<MainMenuController>().ChangeResolution();
        }
        catch (Exception)
        {

            
        }

    }

    // Update is called once per frame
    void Update()
    {

    }
}
