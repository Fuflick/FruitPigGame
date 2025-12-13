using UnityEngine;
using TMPro;

public class Game_Timer : MonoBehaviour
{
	public float gameTime = 60f;
	public TextMeshProUGUI timerText;
	public Game_Controller gameController;

	private float remainingTime;
	private bool isFinished = false;

	void Start()
	{
		remainingTime = gameTime;
		UpdateTimerUI();
	}

	void Update()
	{
		if (isFinished) return;

		remainingTime -= Time.deltaTime;
		UpdateTimerUI();

		if (remainingTime <= 0f)
		{
			remainingTime = 0f;
			isFinished = true;

			if (gameController != null)
				gameController.GameOver();
		}
	}

	private void UpdateTimerUI()
	{
		if (timerText != null)
			timerText.text = "Time: " + Mathf.CeilToInt(remainingTime);
	}

	public void ResetTimer()
	{
		remainingTime = gameTime;
		isFinished = false;
		enabled = true;
	}
}
