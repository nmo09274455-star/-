using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RPSGame : MonoBehaviour
{
    public TMP_Text playerText;
    public TMP_Text computerText;
    public TMP_Text resultText;
    public TMP_Text scoreText;

    public Image playerImage;
    public Image computerImage;

    public Sprite scissorsSprite;
    public Sprite rockSprite;
    public Sprite paperSprite;

    private int win = 0;
    private int draw = 0;
    private int lose = 0;

    private string[] choices = { "Scissors", "Rock", "Paper" };

    void Start()
    {
        ResetGame();
    }

    public void PlayScissors()
    {
        PlayGame(0);
    }

    public void PlayRock()
    {
        PlayGame(1);
    }

    public void PlayPaper()
    {
        PlayGame(2);
    }

    void PlayGame(int player)
    {
        int computer = Random.Range(0, 3);

        // Display choices
        playerText.text = "PLAYER\n" + choices[player];
        computerText.text = "COMPUTER\n" + choices[computer];

        // Change hand images
        playerImage.sprite = GetSprite(player);
        computerImage.sprite = GetSprite(computer);

        // Show hand images
        playerImage.enabled = true;
        computerImage.enabled = true;
        
        // Determine the winner
        if (player == computer)
        {
            resultText.text = "DRAW!";
            resultText.color = Color.yellow;
            draw++;
        }
        else if (
            (player == 0 && computer == 2) ||
            (player == 1 && computer == 0) ||
            (player == 2 && computer == 1))
        {
            resultText.text = "YOU WIN!";
            resultText.color = Color.green;
            win++;
        }
        else
        {
            resultText.text = "YOU LOSE!";
            resultText.color = Color.red;
            lose++;
        }

        UpdateScore();
    }

    Sprite GetSprite(int choice)
    {
        if (choice == 0)
        {
            return scissorsSprite;
        }
        else if (choice == 1)
        {
            return rockSprite;
        }
        else
        {
            return paperSprite;
        }
    }

    void UpdateScore()
    {
        scoreText.text = "Wins: " + win
            + " / Draws: " + draw
            + " / Losses: " + lose;
    }

    public void ResetGame()
    {
        win = 0;
        draw = 0;
        lose = 0;

        playerText.text = "PLAYER";
        computerText.text = "COMPUTER";

        playerImage.enabled = false;
        computerImage.enabled = false;

        resultText.text = "Make your choice!";
        resultText.color = Color.white;

        UpdateScore();
    }
}