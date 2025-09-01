using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class ScoreManager : MonoBehaviour
{
    public int roomScore;
    public int pointScore;
    public string runnerName;
    [SerializeField]
    GameObject fadeOutMenu;
    [SerializeField]
    GameObject overCanvas;

    public ScoreManager(int pointScore, int roomScore, string runnerName)
    {
        this.roomScore = roomScore;
        this.pointScore = pointScore;
        this.runnerName = runnerName;
    }

    public ScoreManager()
    {

    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
    }

    public void ClearAllScores()
    {

        for (int i = 0; i < 10; i++)
        {
            PlayerPrefs.SetInt("Score" + i, 0);
            PlayerPrefs.SetInt("Rooms" + i, 0);
        }

    }
    public List<ScoreManager> ReturnAllScores()
    {
        List<ScoreManager> allScores = new List<ScoreManager>();
        allScores.Add(new ScoreManager(PlayerPrefs.GetInt("Score0", 10000), PlayerPrefs.GetInt("Rooms0", 10), PlayerPrefs.GetString("RunnerName0", "Smile")));
        allScores.Add(new ScoreManager(PlayerPrefs.GetInt("Score1", 9000), PlayerPrefs.GetInt("Rooms1", 9), PlayerPrefs.GetString("RunnerName1", "Emils")));
        allScores.Add(new ScoreManager(PlayerPrefs.GetInt("Score2", 8000), PlayerPrefs.GetInt("Rooms2", 8), PlayerPrefs.GetString("RunnerName2", "Limes")));
        allScores.Add(new ScoreManager(PlayerPrefs.GetInt("Score3", 7000), PlayerPrefs.GetInt("Rooms3", 7), PlayerPrefs.GetString("RunnerName3", "Melis")));
        allScores.Add(new ScoreManager(PlayerPrefs.GetInt("Score4", 6000), PlayerPrefs.GetInt("Rooms4", 6), PlayerPrefs.GetString("RunnerName4", "Simel")));
        allScores.Add(new ScoreManager(PlayerPrefs.GetInt("Score5", 5000), PlayerPrefs.GetInt("Rooms5", 5), PlayerPrefs.GetString("RunnerName5", "Ilems")));
        allScores.Add(new ScoreManager(PlayerPrefs.GetInt("Score6", 4000), PlayerPrefs.GetInt("Rooms6", 4), PlayerPrefs.GetString("RunnerName6", "Misel")));
        allScores.Add(new ScoreManager(PlayerPrefs.GetInt("Score7", 3000), PlayerPrefs.GetInt("Rooms7", 3), PlayerPrefs.GetString("RunnerName7", "Lisme")));
        allScores.Add(new ScoreManager(PlayerPrefs.GetInt("Score8", 2000), PlayerPrefs.GetInt("Rooms8", 2), PlayerPrefs.GetString("RunnerName8", "Milse")));
        allScores.Add(new ScoreManager(PlayerPrefs.GetInt("Score9", 1000), PlayerPrefs.GetInt("Rooms9", 1), PlayerPrefs.GetString("RunnerName9", "Slime")));

        List<ScoreManager> SortedList = allScores.OrderByDescending(o => o.roomScore).ToList();

        return SortedList;
    }

    public void SaveNewScore(int pointScore, int roomScore, string runnerName)
    {

        List<ScoreManager> SortedList = ReturnAllScores();
        for (int i = 0; i < SortedList.Count; i++)
        {
            if (roomScore > SortedList[i].roomScore)
            {
                Debug.Log(SortedList[i].roomScore);
                SortedList.Insert(i, new ScoreManager(pointScore, roomScore, runnerName));
                break;
            }
        }
        for (int i = 0; i < 10; i++)
        {
            PlayerPrefs.SetInt("Rooms" + i, SortedList[i].roomScore);
            PlayerPrefs.SetInt("Score" + i, SortedList[i].pointScore);
            PlayerPrefs.SetString("RunnerName" + i, SortedList[i].runnerName);
        }

    }
    public void ShowScoresInDebug()
    {
        List<ScoreManager> SortedList = ReturnAllScores();
        for (int i = 0; i < 10; i++)
        {

            Debug.Log("Rooms: " + SortedList[i].roomScore + " / Score: " + SortedList[i].pointScore);
        }

    }

    public void SaveScoreFadeOut()
    {

        SaveNewScore(pointScore, roomScore, runnerName);
        Instantiate(fadeOutMenu, overCanvas.transform);
    }

}
