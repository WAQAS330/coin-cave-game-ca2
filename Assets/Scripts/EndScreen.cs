using UnityEngine;
using UnityEngine.UI;

public class EndScreen : MonoBehaviour
{
    public Text titleText;
    public Text scoreText;
    public GameObject nextButton;
    public GameObject tryAgainButton;
    public GameObject playAgainButton;

    void Start()
    {
        nextButton.SetActive(false);
        tryAgainButton.SetActive(false);
        playAgainButton.SetActive(false);

        if (GameManager.result == "win")
        {
            titleText.color = new Color(0.45f, 0.85f, 0.6f);

            if (GameManager.currentLevel == 7)
            {
                titleText.text = "You Escaped the Cave";
                playAgainButton.SetActive(true);
            }
            else
            {
                titleText.text = "Level " + GameManager.currentLevel + " Complete";
                nextButton.SetActive(true);
            }
        }
        else
        {
            titleText.color = new Color(0.95f, 0.45f, 0.4f);
            titleText.text = "Game Over";
            tryAgainButton.SetActive(true);
        }

        scoreText.text = "Total score: " + GameManager.score;
    }
}
