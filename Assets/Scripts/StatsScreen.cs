using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class StatsScreen : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI gamesPlayed;
    [SerializeField] private TextMeshProUGUI gamesWon;
    [SerializeField] private TextMeshProUGUI gamesWonOnEasy;
    [SerializeField] private TextMeshProUGUI gamesWonOnNormal;
    [SerializeField] private TextMeshProUGUI gamesWonOnHard;

    private void OnEnable()
    {
        gamesPlayed.text = "Игр сыграно: " + PlayerPrefs.GetInt("GamesPlayed").ToString();
        gamesWon.text = "Игр выиграно: " + PlayerPrefs.GetInt("GamesWon").ToString();
        gamesWonOnEasy.text = PlayerPrefs.GetInt("GamesWonOnEasy").ToString();
        gamesWonOnNormal.text = PlayerPrefs.GetInt("GamesWonOnNormal").ToString();
        gamesWonOnHard.text = PlayerPrefs.GetInt("GamesWonOnHard").ToString();
    }
}
