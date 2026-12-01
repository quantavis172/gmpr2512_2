using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class ScoreForGameManager : MonoBehaviour
{
    [SerializeField] GameState gameState;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (SceneManager.GetActiveScene().name == "Scene01")
        {
            gameState.score = 0;
            gameState.lives = 3;
            gameState.playerWon = false;


        }

        UpdateScore();
    }
    void Update()
    {
        UpdateScore();
    }
    [SerializeField] Button _scoreButton;
  
    [SerializeField] Label _scoreText;
    [SerializeField] Label _livesText;




    private void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        _scoreButton = root.Q<Button>("ScoreButton");
        _scoreText = root.Q<Label>("ScoreText");
        _livesText = root.Q<Label>("LivesText");



        if (_scoreButton != null)
        {
            _scoreButton.clicked += IncrementScore;
        }

        //if (_scoreText != null)
        //{
        //    _scoreText.text = gameState.score.ToString();
        //}
        UpdateScore();
    }

    private void OnDisable()
    {
        if (_scoreButton != null)
        {
            _scoreButton.clicked -= IncrementScore;
        }
    }

    void IncrementScore()
    {
        gameState.score++;
        if (_scoreText != null)
        {
            UpdateScore();
        }
    }

    void UpdateScore()
    {
        if (_scoreText != null)
        {
            _scoreText.text = gameState.score.ToString();
        }

        if (_livesText != null)
        {
            _livesText.text = "Lives: " + gameState.lives;
          //  _livesText.text = "TEST";
        }
    }

}