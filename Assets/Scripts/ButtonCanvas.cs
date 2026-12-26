using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using EZCameraShake;

public class ButtonCanvas : MonoBehaviour {

	public static ButtonCanvas instance;

	[SerializeField]
	public Color yellow, red, grey;
	public Text levelTo, levelFrom, scoreText, bestScoreText, 
				levelNoText, loseTimerText, scoreLoseText, levelNoLoseText, bossLevelText;
	public int score;
	public float loseTimer = 5f;
	float loseTimerHolder;
	public float winWait, countdownWait = 2f;
	public Image[] subLevelsImages;
	int subLevelNo = 1;
	public int currentLevel = 1;
	public int currentsubLevel =1;
	public int totalObstacles;
	public int currentObstaclesNo;
	GameObject currentPrefab;
	public GameObject winPanel, menuPanel, hudPanel, losePanel, timerPanel;
	public GameObject[] levelPrefabs;
	public GameObject[] bossPrefabs;
	
	public Sprite[] bgs;
	public Material obstacleMaterials;
	public Material glassMaterial;
	public Color[] obstacleColors;
	public Color[] glassColors;
	CannonController player;
	int extraBallsToAdd = 0;

	bool initialized, canStartCountDown;



	void Start () 
	{	instance = this;	
		
		BGColorChange();
		menuPanel.SetActive(true);
		hudPanel.SetActive(false);
		winPanel.SetActive(false);
		losePanel.SetActive(false);
		player = GameObject.FindGameObjectWithTag("Player").GetComponent<CannonController>();
		if(PlayerPrefs.GetInt("LevelSet")>0)
		{
			currentLevel = PlayerPrefs.GetInt("LevelSet");
		}
		else
		{
			PlayerPrefs.SetInt("LevelSet", 1);
		}
		
		// Initialize();
		
	}
	
	void Update ()
	{
		if(initialized && player.start)
		{
			CheckWin();
			CheckLose();
		}
		TextUpdate();
		if(Input.GetKeyDown(KeyCode.D))
		{
			PlayerPrefs.DeleteAll();
		}
		
	}	

	void CheckWin()
	{
		GameObject[] obstacles = GameObject.FindGameObjectsWithTag("Obstacles");
		currentObstaclesNo = obstacles.Length;
		if(currentObstaclesNo <= 0)
		{//Win
			// player.start = false;
			if(player.noOfBalls >0 && currentsubLevel< 5)
			{
				extraBallsToAdd = player.noOfBalls;
			}
			subLevelsImages[currentsubLevel-1].color = Color.green;
			currentsubLevel ++;
			initialized = false;
			if(currentsubLevel >5)
			{			
				player.start = false;	
				levelTo.GetComponentInParent<Image>().color = Color.magenta;
				winPanel.SetActive(true);				
			}
			else
			{
				Invoke("Initialize", winWait);
			}
		}
	}
	
	void CheckLose()
	{
		if(player.noOfBalls <=0)
		{
			Invoke("CanStartCountdown", countdownWait);
		}
		else
		{
			canStartCountDown = false;
		}
		if(currentObstaclesNo > 0 && canStartCountDown && !losePanel.activeSelf)
		{
			timerPanel.SetActive(true);
			Debug.Log("Losing");
			loseTimerText.gameObject.SetActive(true);
			loseTimerHolder -= Time.deltaTime;
			loseTimerText.text = Mathf.RoundToInt(loseTimerHolder).ToString();
			if(loseTimerHolder <=0)
			{
				losePanel.SetActive(true);
				loseTimerText.gameObject.SetActive(false);
				PostLose();
			}
		}
		else
		{
			loseTimerText.gameObject.SetActive(false);
			loseTimerHolder = loseTimer;
			timerPanel.SetActive(false);
		}		
	}

	public void rewarded_video()
	{
        adMobAdsScript.intance.showRewarded();
		//AdMobManager._AdMobInstance.showRewardVideo ();
	}
	public void video()
	{
		player.AddBalls (3);
		hudPanel.SetActive(true);
		menuPanel.SetActive(false);
		winPanel.SetActive(false);
		losePanel.SetActive(false);
	}

	void PostLose()
	{
		hudPanel.SetActive(false);
		losePanel.SetActive(true);
		if(score > PlayerPrefs.GetInt("BestScore"))
		{
			PlayerPrefs.SetInt("BestScore", score);
		}
	}

	void Initialize()
	{		
		if(currentPrefab != null)
		{
			Destroy(currentPrefab.gameObject);
		}
		levelFrom.GetComponentInParent<Image>().color = Color.magenta;		
		subLevelsImages[currentsubLevel-1].color = Color.magenta;
		bossLevelText.gameObject.SetActive(false);
		if(currentLevel == 1 && currentsubLevel<5)
		{
			currentPrefab =	Instantiate(levelPrefabs[currentsubLevel-1]);
			// player.noOfBalls = 5;
		}
		if(currentsubLevel == 5)
		{
			currentPrefab =	Instantiate(bossPrefabs[Random.Range(0, bossPrefabs.Length)]);
			bossLevelText.gameObject.SetActive(true);
			CameraShaker.Instance.ShakeOnce(3f,5f, 0.5f, 0.8f);
			// player.noOfBalls = 20;
		}
		if(currentLevel >1 && currentsubLevel <5)
		{
			currentPrefab =	Instantiate(levelPrefabs[Random.Range(0, levelPrefabs.Length)]);
			// player.noOfBalls = 5;
		}
		player.noOfBalls = currentPrefab.GetComponent<NoOfBalls>().noOfBalls;
		player.AddExtraBalls(extraBallsToAdd);
		extraBallsToAdd = 0;
		GameObject[] obstacles = GameObject.FindGameObjectsWithTag("Obstacles");
		totalObstacles = obstacles.Length;
		initialized = true;
		// new prefab
	}
	public void AddScore()
	{
		score ++;
	}
	void CanStartCountdown()
	{
		canStartCountDown = true;
	}

	void TextUpdate()
	{
		scoreText.text = score.ToString();
		levelFrom.text = currentLevel.ToString();
		levelTo.text = (currentLevel+1).ToString();
		bestScoreText.text = PlayerPrefs.GetInt("BestScore").ToString();
		levelNoText.text = "Level  " + PlayerPrefs.GetInt("LevelSet").ToString();
		levelNoLoseText.text = "Level " + currentLevel.ToString();
		scoreLoseText.text = "Score: " + score.ToString();
	}

	public void NextLevel()
	{
		player.start = true;
		winPanel.SetActive(false);		
		LevelUp();	
		Initialize();
		BGColorChange();
		if(FindObjectOfType<AdMobManager>() != null)
		{
			//AdMobManager._AdMobInstance.showInterstitial();
		}
	}
	void LevelUp()
	{
		currentsubLevel = 1;
		currentLevel ++;
		player.noOfExtraballs = 0;
		PlayerPrefs.SetInt("LevelSet", currentLevel);	
		levelFrom.GetComponentInParent<Image>().color = Color.black;
		levelTo.GetComponentInParent<Image>().color = Color.black;
		for (int i = 0; i < subLevelsImages.Length; i++)
		{
			subLevelsImages[i].color = Color.black;
		}
	}

	public void Play()
	{
		hudPanel.SetActive(true);
		menuPanel.SetActive(false);
		winPanel.SetActive(false);
		losePanel.SetActive(false);
		Initialize();
		player.start = true;
	}
	public void Retry()
	{
		SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
		if(FindObjectOfType<AdMobManager>() != null)
		{
            adMobAdsScript.intance.showInterstitialAd();
			//AdMobManager._AdMobInstance.showInterstitial();
		}
	}
	void BGColorChange()
	{
		int randomBg = Random.Range(0, bgs.Length);
		Camera.main.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = 
														bgs[randomBg];

		if(randomBg == 0)
		{
			obstacleMaterials.color = obstacleColors[0];
			glassMaterial.color = glassColors[0];
		}
		else if(randomBg == 1)
		{
			obstacleMaterials.color = obstacleColors[1];
			glassMaterial.color = glassColors[1];
		}
		else if(randomBg == 2)
		{
			obstacleMaterials.color = obstacleColors[2];
			glassMaterial.color = glassColors[2];
		}
		else if(randomBg == 3)
		{
			obstacleMaterials.color = obstacleColors[3];
			glassMaterial.color = glassColors[3];
		}
		else if(randomBg == 4)
		{
			obstacleMaterials.color = obstacleColors[4];
			glassMaterial.color = glassColors[4];
		}
		
	}
}

