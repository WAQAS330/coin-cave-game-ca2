using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public Text levelText;
    public Text coinText;
    public Text timeText;
    public Text infoText;
    public int level = 1;
    public int totalCoins = 3;
    public float timeLeft = 30f;

    public static int currentLevel = 1;
    public static int coins = 0;
    public static int coinsInLevel = 0;
    public static int score = 0;
    public static string result = "";

    bool gameOver = false;

    void Start()
    {
        currentLevel = level;
        coins = 0;
        coinsInLevel = totalCoins;
        result = "";
        levelText.text = "Level " + level + " / 7";
        infoText.text = "Grab a coin, then head for the door";
    }

    void Update()
    {
        if (gameOver)
        {
            return;
        }

        timeLeft = timeLeft - Time.deltaTime;

        if (timeLeft <= 0)
        {
            timeLeft = 0;
            EndGame("time");
        }

        coinText.text = "Coins " + coins + " / " + totalCoins;
        timeText.text = "Time " + Mathf.Ceil(timeLeft);
    }

    public void AddCoin()
    {
        coins = coins + 1;
        infoText.text = "The door is open. Leave now or keep collecting";
    }

    public void EndGame(string reason)
    {
        if (gameOver)
        {
            return;
        }

        gameOver = true;
        result = reason;

        if (reason == "win")
        {
            score = score + coins;
        }

        SceneManager.LoadScene("End");
    }
}
