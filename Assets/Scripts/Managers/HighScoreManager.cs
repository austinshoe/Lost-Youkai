using TMPro;
using UnityEngine;

public class HighScoreManager : MonoBehaviour
{
    public TMP_Text currentScoreText; // Stores the text of our current game's score for display
    public TMP_Text[] highScoreTexts; // stores the best three scores for display
    private int numHighScores = 5; // how many high score texts we have

    public void UpdateScores()
    {
        // Show current score
        currentScoreText.text = "YOUR SCORE: " + GameManager.instance.GetScore();

        // display top scores
        int[] topScores = GetHighScores();
        for (int i = 0; i < highScoreTexts.Length && i < topScores.Length; i++)
        {
            highScoreTexts[i].text = $"# {i + 1}: {topScores[i]}";
        }
    }

    private int[] GetHighScores()
    {
        int[] results = new int[numHighScores];

        for (int i = 0; i < numHighScores; i++)
        {
            int score = PlayerPrefs.GetInt("HighScore" + i.ToString(), 10000);
            results[i] = score;
        }

        return results;
    }

    public void SaveHighScore()
    {
        int newScore = GameManager.instance.GetScore();

        // load the existing scores, plus one more slot 
        int[] highScores = new int[numHighScores + 1];

        for (int i = 0; i < numHighScores; i++)
        {
            highScores[i] = PlayerPrefs.GetInt("HighScore" + i.ToString(), 10000);
        }

        // add the new score to the array and sort it
        highScores[numHighScores] = newScore;

        // sort the scores from smallest to biggest
        System.Array.Sort(highScores);

        // and reverse it so that 0 is the highest
        System.Array.Reverse(highScores);

        for (int i = 0; i < numHighScores; i++)
        {
            PlayerPrefs.SetInt("HighScore" + i, highScores[i]);
        }
    }
}
