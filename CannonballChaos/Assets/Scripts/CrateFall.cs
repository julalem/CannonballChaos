using UnityEngine;

public class CrateFall : MonoBehaviour
{
	private bool scored = false;

	void Update()
	{
		if (!scored && transform.position.y < -1f)
		{
			scored = true;
			GameManager.Instance.AddScore(10);
			Destroy(gameObject, 1f);
		}
	}
}