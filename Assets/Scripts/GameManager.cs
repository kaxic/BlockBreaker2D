using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    private enum GameState
    {
        Playing,
        Clear,
        GameOver
    }

    public static GameManager Instance { get; private set; }


    [Header("Game Objects")]
    [SerializeField] private BallController ballController;
    [SerializeField] private PaddleController paddleController;


    [Header("UI")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI resultText;


    [Header("Game Rules")]
    [SerializeField] private float gameOverY = -5.5f;


    [Header("Runtime Debug")]
    [SerializeField] private int score = 0;
    [SerializeField] private int remainingBricks = 0;
    [SerializeField] private GameState currentState = GameState.Playing;


    public int Score => score;
    public int RemainingBricks => remainingBricks;


    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Debug.LogError("GameManagerが複数存在しています。");
            enabled = false;
            return;
        }
        if (ballController == null || paddleController == null 
            || scoreText == null || resultText == null)
        {
            Debug.LogError("GameManagerの参照が不足しています。");
            enabled = false;
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        Brick[] bricks = FindObjectsByType<Brick>(FindObjectsSortMode.None);
        remainingBricks = 0;
        foreach (Brick brick in bricks)
        {
            if (brick.IsBreakable)
            {
                remainingBricks++;
            }
        }


        score = 0;
        currentState = GameState.Playing;


        UpdateScoreUI();

        resultText.gameObject.SetActive(false);

        Debug.Log($"GAME START: BRICKS = {remainingBricks}");


        if (remainingBricks == 0)
        {
            Debug.LogWarning("Brickが0個です。配置を確認してください。");
        }
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        if(currentState!=GameState.Playing)
        {
            return;
        }

        if (ballController.transform.position.y < gameOverY)
        {
            FinishGame(GameState.GameOver);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }


    public void OnBrickDestroyed(int points)
    {
        if(currentState != GameState.Playing)
        {
            return;
        }

        score += Mathf.Max(0, points);
        remainingBricks = Mathf.Max(0, remainingBricks - 1);

        UpdateScoreUI();

        if (remainingBricks == 0)
        {
            FinishGame(GameState.Clear);
        }
    }

    private void UpdateScoreUI()
    {
        scoreText.text = $"SCORE: {score:D4}";
    }

    private void FinishGame(GameState result)
    {
        if(currentState!= GameState.Playing)
        {
            return;
        }


        currentState = result;

        ballController.enabled = false;
        Rigidbody2D ballRb = ballController.GetComponent<Rigidbody2D>();
        ballRb.linearVelocity = Vector2.zero;
        ballRb.simulated = false;

        paddleController.enabled = false;


        if (result == GameState.Clear)
        {
            resultText.text = "GAME CLEAR!\nPRESS R TO RESTART";
            resultText.color = Color.green;
            Debug.Log("GAME CLEAR!");
        }
        else
        {
            resultText.text = "GAME OVER\nPRESS R TO RESTART";
            resultText.color= Color.red;
            Debug.Log("GAME OVER");
        }

        resultText.gameObject.SetActive(true);
    }
}
