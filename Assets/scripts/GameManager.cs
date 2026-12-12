
using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.InputSystem;
public class GameManager : MonoBehaviour
{
    public GameObject startMenu;
    public GameObject gameCanvas;
    public GameObject gameOver;
    public GameObject gameObjects;
    public GameObject bricks;
    public bool isPlaying = false;
    public BallControl ball;
    public List<int> scores = new List<int>();

    public TMP_Text recentScore;
    public TMP_Text highScore;
    public TMP_Text top5;

    void Start()
    {
        startMenu.SetActive(true);
        gameCanvas.SetActive(false);
        gameOver.SetActive(false);
        gameObjects.SetActive(false);
        
        for (int i = 0; i < 5; i++)
        {
            if (PlayerPrefs.HasKey("Score" + i))
            {
                scores.Add(PlayerPrefs.GetInt("Score" + i));
            }
        }
    }

    private void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (startMenu.activeSelf == true)
            {
                StartGame();
            }
            else if (gameOver.activeSelf == true)
            {
                Restart();
            }
        }
    }

    public void StartGame()
    {
        for (int i = 0; i < bricks.transform.childCount; i++)
        {
            bricks.transform.GetChild(i).gameObject.SetActive(true);
        }
        startMenu.SetActive(false);
        gameCanvas.SetActive(true);
        gameOver.SetActive(false);
        gameObjects.SetActive(true);
        ball.ResetBallPosition();

        isPlaying = true;
    }
    public void EndGame()
    {
        if (isPlaying == false)
        {
            return;
        }

        isPlaying = false;

        gameCanvas.SetActive(false);
        gameObjects.SetActive(false);
        gameOver.SetActive(true);
        scores.Add(ball.score);
        scores.Sort();
        scores.Reverse();
        for (int i = 0; i < scores.Count && i < 5; i++)
        {
            PlayerPrefs.SetInt("Score" + i, scores[i]);
        }

        PlayerPrefs.Save();
        recentScore.text = "Recent Score: " + ball.score;
        highScore.text = "High Score: " + scores[0];

        top5.text = "TOP 5\n";

        for (int i = 0; i < scores.Count && i < 5; i++)
        {
            top5.text += (i + 1) + ". " + scores[i] + "\n";
        }
    }
    public void Restart()
    {
        isPlaying = false;

        startMenu.SetActive(true);
        gameCanvas.SetActive(false);
        gameOver.SetActive(false);
        gameObjects.SetActive(false);
    }
}
