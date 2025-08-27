using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{


    private Spawner spawner;
    public GameObject title;
    private Vector2 screenBounds;
    public GameObject splash;
    [Header("Player")]
    public GameObject playerPrefab;
    private GameObject player;
    private bool gameStarted = false;
    [Header("Score")]
    public TMP_Text scoreText;
    public int pointsWorth = 1;
    private int score;
    private bool smokedCleared = true;
    public TMP_Text bestScoreText;
    private bool beatBestScore;
    private int bestScore = 0;   

    public Color normalColor;
    public Color bestScoreColor;

    private void Awake()    
    {
        spawner = GameObject.Find("Spawner").GetComponent<Spawner>();
        screenBounds = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, Camera.main.transform.position.z));
        scoreText.enabled = false;
        bestScoreText.enabled = true;

    }

    // Start is called before the first frame update
    void Start()
    {
        spawner.active = false;
        title.SetActive(true);
        splash.SetActive(false);

        bestScore = PlayerPrefs.GetInt("BestScore");
        bestScoreText.text = "Best Score:" + bestScore.ToString();
    }

    // Update is called once per frame
    void Update()
    {
       
        
        if (!gameStarted)
        {
            if (Input.anyKeyDown && smokedCleared)
            {
                ResetGame();
                  bestScoreText.enabled = true;
                smokedCleared = false;
            }
        }
        else
        {
            if (!player)
            {
                OnPlayerKilled();
            }
        }

        var nextBomb = GameObject.FindGameObjectsWithTag("Bomb");
        foreach(GameObject bombObject in nextBomb)
        {
            Debug.Log("from foreach loop");
            if (bombObject.transform.position.y < (-screenBounds.y - 9))
            {            
                if (gameStarted)
                {
                    score+= pointsWorth;
                    scoreText.text = "Score: " + score.ToString();
                }

                Destroy(bombObject);
            }

            ///Destroy(bombObject);
        }

        
    }

    void OnPlayerKilled()
        {
            spawner.active = false;
            gameStarted = false;
            splash.SetActive(true);
            bestScoreText.enabled = true;

            if (score > bestScore)
            {

                //bestScoreText.color = bestScoreColor;

                bestScore = score;
                PlayerPrefs.SetInt("BestScore", bestScore);
                beatBestScore = true;
                bestScoreText.text = "Best Score: " + bestScore.ToString();
                
            }

        }

    void ResetGame()
    {
       // bestScoreText.color = normalColor;
        spawner.active = true;
        title.SetActive(false);
        Invoke("SplashScreen", 2f);
        splash.SetActive(false);
        scoreText.enabled = true;
        score = 0;

        beatBestScore = false;
        bestScoreText.enabled = true;


        scoreText.text = "Score: " + score.ToString();

        
        player = Instantiate(playerPrefab,new Vector3(0, 0, 0), playerPrefab.transform.rotation);
        gameStarted = true;
        scoreText.enabled = true;
        score  = 0;
        Debug.Log("from ResetGame()");
    }

    void SplashScreen()
        {
          smokedCleared = true;
          //splash.SetActive(true);  
            bestScoreText.enabled = true;
        }


    
}
