using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance; 

    public int StartingLives = 3;
    public int PointsPerLife = 500;
    public GameObject Level;
    public GameObject Player;
    public TextMeshPro PointText;
    public TextMeshPro LivesText;
    public TextMeshPro HealthText;
    public GameObject GameOverScreen;

    

    private int Highscore = 0;
    private int Points = 0;
    public int Lives = 0;
    public bool DoingGame = false;
    private SpaceCamera foundCamera;
    private MenuHandler menuHandler; 

    void Awake()
    {
        if (instance == null) {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        menuHandler = GameObject.FindFirstObjectByType<MenuHandler>();
        foundCamera = GameObject.FindFirstObjectByType<SpaceCamera>();
    }

    public virtual void UpdateLivesText()
    {
        LivesText.text = "LIVES: "  + Lives.ToString();
    }

    public virtual void UpdateScoreText()
    {
        PointText.text = "SCORE: "  + Points.ToString();
    }

    public virtual void UpdateHealthbar()
    {
        HealthText.text = "HEALTH: "  + HealthText.ToString();
    }

    public virtual void StartGame()
    {
        Level.SetActive(true);
        Player.SetActive(true);
        Player.GetComponent<Transform>().position = new Vector3(0,0,0);
        Points = 0;
        Lives = StartingLives;
        DoingGame = true;
        foundCamera.StartCamera();
    }

    public virtual void EndGame()
    {
        Level.SetActive(false);
        Player.SetActive(false);
        DoingGame = false;
        if (Points > Highscore)
        {
            Highscore = Points;
        }
        menuHandler.ChangeMenu(GameOverScreen, false);
    }

    public virtual void addPoints(int NewPoints)
    {
        Points += NewPoints;
    }
}
