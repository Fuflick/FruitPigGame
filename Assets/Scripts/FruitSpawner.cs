using UnityEngine;

public class FruitSpawner : MonoBehaviour
{
	public GameObject[] fruitPrefabs; // массив фруктов
	public float spawnRate = 1f; // каждые n секунд
	public float minX = -8f, maxX = 8f; // диапазон по горизонтали
	public float minY = 6f, maxY = 6f; // стартовая высота
	public float minSpeed = 1f, maxSpeed = 2f;

	void Start()
	{
		InvokeRepeating("SpawnFruit", 1f, spawnRate);
	}

	void SpawnFruit()
	{
		if (fruitPrefabs == null || fruitPrefabs.Length == 0)
		{
			return;
		}

		int index = Random.Range(0, fruitPrefabs.Length);
		float x = Random.Range(minX, maxX);
		float y = maxY;

		// Instantiate сразу с позицией
		GameObject fruit = Instantiate(fruitPrefabs[index], new Vector3(x, y, 0), Quaternion.identity);

		Rigidbody2D rb = fruit.GetComponent<Rigidbody2D>();
		if (rb != null)
		{
			rb.gravityScale = Random.Range(minSpeed, maxSpeed);
		}
	}
}
