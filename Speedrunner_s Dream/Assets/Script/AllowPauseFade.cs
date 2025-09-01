using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AllowPauseFade : MonoBehaviour
{
    [SerializeField]
    GameObject gameStateManager;
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {

        gameStateManager.GetComponent<GameStateScript>().allowPause = false;
    }

    private void OnDestroy()
    {

        gameStateManager.GetComponent<GameStateScript>().allowPause = true;
    }
}
