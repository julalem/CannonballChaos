using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
	public static GameManager Instance;

	public TextMeshProUGUI scoreText;
	public TextMeshProUGUI shotsText;
	public GameObject endPanel;

	private int score = 0;
	public int shotsLeft = 5;

	void Awake()
	{
		Instance = this;
	}

	public void AddScore(int points)
	{
		score += points;
		scoreText.text = "Score: " + score;
	}

	public void UseShot()
	{
		shotsLeft--;
		shotsText.text = "Shots: " + shotsLeft;
		if (shotsLeft <= 0)
			Invoke("EndGame", 2f);
	}

	void EndGame()
	{
		endPanel.SetActive(true);
	}

	public void Restart()
	{
		SceneManager.LoadScene("Game");
	}

	public void GoToMenu()
	{
		SceneManager.LoadScene("MainMenu");
	}
}