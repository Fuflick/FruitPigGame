using UnityEngine;
using TMPro;

public class Score_Manager : MonoBehaviour
{
  public static Score_Manager Instance;
  public TextMeshProUGUI scoreText;

  private int score = 0;

  private void Awake()
  {
    Instance = this;
  } 

public void AddPoints(int pointsToAdd)
{ 
  score += pointsToAdd;
  UpdateScoreUI();
} 

  public void ResetScore()
  { 
    score = 0;
    UpdateScoreUI();
  } 

  private void UpdateScoreUI()
  { 
    if (scoreText != null)
      scoreText.text = "Score: " + score;
  } 

  public void MissFruit()
  { 
    score -= 1;
    UpdateScoreUI();
    if (score < 0)
    { 
      Debug.Log("Score < 0 → Game Over");
      Game_Controller.Instance.GameOver();
    }
  }
}
