using UnityEngine;

public class PlayerController : MonoBehaviour
{
  [Header("Движение")]
  public float speed = 10f;
  public float deadY = -7f;

  private bool isDead = false;

  void Update()
{
    if (isDead) return;

    float inputX = Input.GetAxis("Horizontal");
    transform.position += new Vector3(inputX * speed * Time.deltaTime, 0, 0);

    // если упал
    if (transform.position.y <= deadY)
    {
      isDead = true;
      Game_Controller.Instance.GameOver();
    }
  }

  public void ResetPlayer()
  {
    isDead = false;
  }
}
