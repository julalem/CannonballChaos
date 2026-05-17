using UnityEngine;

public class CrateSpawner : MonoBehaviour
{
	public GameObject cratePrefab;
	public Vector3 startPosition = new Vector3(0, 0.75f, 4f);

	void Start()
	{
		int rows = 4;
		for (int layer = 0; layer < rows; layer++)
		{
			int cratersInRow = rows - layer;
			for (int i = 0; i < cratersInRow; i++)
			{
				Vector3 pos = startPosition + new Vector3(
					(i - cratersInRow / 2f + 0.5f) * 1.05f,
					layer * 1.05f,
					0
				);
				Instantiate(cratePrefab, pos, Quaternion.identity);
			}
		}
	}
}