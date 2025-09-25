using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] GameObject gameEndScreen;
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] GameObject GameOverCanvas;
    public float score = 0;
    [SerializeField] GameObject Player;
    Player playerScript;
    bool gameHasEnded = false;

    private void Start() 
    {
        if (Player != null)
        {
            playerScript = Player.GetComponent<Player>();
        }

    }

    private void Update() 
    {
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }

        GameOver();
    }

    void GameOver()
    {
        if (playerScript != null && playerScript.gameOver)
        {
            if (!gameHasEnded)
            {
                if (gameEndScreen != null)
                {
                    Instantiate(gameEndScreen, transform.position, Quaternion.identity);
                }

                if (GameOverCanvas != null)
                {
                    GameOverCanvas.SetActive(true);
                }

                gameHasEnded = true;
            }
        }
    }

    public void Retry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void StartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
