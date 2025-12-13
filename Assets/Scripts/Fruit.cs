using UnityEngine;

public class Fruit : MonoBehaviour
{
	public int points = 1;
	public float deadY = -7f;

	private bool isProcessed = false;

	private void Update()
	{
		if (!isProcessed && transform.position.y <= deadY)
		{
			isProcessed = true;

			Score_Manager.Instance.MissFruit();

			Destroy(gameObject);
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (isProcessed) return;

		if (other.CompareTag("Player"))
		{
			isProcessed = true;

			Score_Manager.Instance.AddPoints(points);

			Destroy(gameObject);
		}
	}
}
