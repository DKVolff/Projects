using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    [SerializeField]
    GameStateScript gameStateManager;
    [SerializeField]
    GameObject pauseMain;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (gameStateManager.isPaused)
        {
            DisableMenu();
            pauseMain.SetActive(true);
        }
        else
        {
            if (pauseMain.activeSelf)
            {
                DisableMenu();
            }

        }
    }

    public void DisableMenu()
    {
        pauseMain.SetActive(false);
    }
}
