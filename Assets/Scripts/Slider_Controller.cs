using System.Threading;
using UnityEngine;
using UnityEngine.UI;

public class Slider_Controller : MonoBehaviour
{
  public Slider slider;       // ползунок
  public Game_Timer timer;  // ссылка на игрока

  void Start()
  {
    if (slider != null && timer != null)
    {
      slider.gameObject.SetActive(false); // скрываем в начале
      slider.minValue = 5f;
      slider.maxValue = 90f;
      slider.value = timer.gameTime;
      slider.onValueChanged.AddListener(OnSliderChanged);
    }
  }

  // Меняем время игры движении ползунка
  private void OnSliderChanged(float value)
{
  if (timer != null)
  {
    timer.gameTime = value;
    timer.ResetTimer(); // сбрасываем таймер, чтобы пересчитать время
  }
}

  // Показываем ползунок
  public void ShowSlider()
  {
    if (slider != null)
      slider.gameObject.SetActive(true);
  }

  // Скрываем ползунок
  public void HideSlider()
  {
    if (slider != null)
      slider.gameObject.SetActive(false);
  }
}
