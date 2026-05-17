using UnityEngine;

public class CannonShooter : MonoBehaviour
{
	public GameObject cannonballPrefab;
	public float shootForce = 25f;
	public float rotateSpeed = 60f;
	private float yAngle = 0f;
	private float xAngle = 45f;

	void Update()
	{
		if (Input.GetKey(KeyCode.LeftArrow))
			yAngle -= rotateSpeed * Time.deltaTime;
		if (Input.GetKey(KeyCode.RightArrow))
			yAngle += rotateSpeed * Time.deltaTime;
		if (Input.GetKey(KeyCode.UpArrow))
			xAngle = Mathf.Clamp(xAngle - rotateSpeed * Time.deltaTime, 10f, 80f);
		if (Input.GetKey(KeyCode.DownArrow))
			xAngle = Mathf.Clamp(xAngle + rotateSpeed * Time.deltaTime, 10f, 80f);

		transform.rotation = Quaternion.Euler(xAngle, yAngle, 0);

		if (Input.GetKeyDown(KeyCode.Space))
		{
			if (GameManager.Instance.shotsLeft <= 0) return;

			Vector3 spawnPos = transform.position + Vector3.up * 1f + transform.forward * 2f;
			GameObject ball = Instantiate(cannonballPrefab, spawnPos, Quaternion.identity);
			Rigidbody rb = ball.GetComponent<Rigidbody>();
			rb.linearVelocity = transform.forward * shootForce;
			Destroy(ball, 5f);

			GameManager.Instance.UseShot();
		}
	}
}