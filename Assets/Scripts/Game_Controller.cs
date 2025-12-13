using UnityEngine;
using UnityEngine.UI;

public class Game_Controller : MonoBehaviour
{
	public static Game_Controller Instance;

	public GameObject gameOverPanel;
	public Button restartButton;
	public PlayerController player;
	public Game_Timer timer;
	public Slider_Controller timeSliderController;

	private bool isGameOver = false;

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		if (restartButton != null)
			restartButton.onClick.AddListener(RestartGame);

		if (gameOverPanel != null)
			gameOverPanel.SetActive(false);
	}

	public void GameOver()
	{
		if (isGameOver) return;

		isGameOver = true;
		Time.timeScale = 0f;

		if (gameOverPanel != null)
			gameOverPanel.SetActive(true);

		if (player != null)
			player.enabled = false;

		if (timeSliderController != null)
			timeSliderController.ShowSlider();

		if (timer != null)
			timer.enabled = false;

		Debug.Log("GAME OVER");
	}

	public void RestartGame()
	{
		Time.timeScale = 1f;

		if (player != null)
		{
			player.enabled = true;
			player.ResetPlayer();
			player.transform.position = Vector3.zero;
		}

		if (timer != null)
			timer.ResetTimer();

		if (timeSliderController != null)
			timeSliderController.HideSlider();

		if (gameOverPanel != null)
			gameOverPanel.SetActive(false);

		Score_Manager.Instance.ResetScore();

		isGameOver = false;
	}
}
