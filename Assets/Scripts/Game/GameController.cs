using UnityEngine;
using UnityEngine.InputSystem;
using System;
using System.Collections;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    //    public static GameController Instance { get; private set; }
    public static event Action<int> OnTimeChanged; // UI event UIManager subscribe
    public float gameTime = 10f; // 3 minutes
    //public TMP_Text timeText;
    public int numOfEnemies = 4; // number of enemies to spawn
    public int increaseEnemiesPerStage = 2;
    public int numOfCoinItems = 2; // number of items to place
    public int increaseCoinItemsPerStage = 1;
    public int numOfHeartItems = 2; // number of heart items to place
    public int increaseHeartItemsPerStage = 2;
    public int numOfAmmoItems = 2; // number of ammo items to place
    public int increaseAmmoItemsPerStage = 2;
    public int numOfChocolateWalls = 1; // number of chocolate wall items to place
    public int increaseChocolateWallsPerStage = 1;
    public int numOfSodaFountains = 1; // number of soda fountains to place
    public int increaseSodaFountainsPerStage = 1;
    public int maxStages = 3;
    public GameObject playerObject;
    public GameObject gameObjectManagerObject;
    public GameObject[] enemyPrefabs; // enemy prefabs that will be added in all stages
    public GameObject[] higherStagePrefabs; // enemy prefabs that will be added in each stage
    public GameObject[] stageTitlePrefabs;
    public GameObject gameOverYouLoseTitlePrefab;
    public GameObject gameOverYouWinTitlePrefab;
    //public GameObject stageTitleObject;
    public Transform canvasTransform; // The Canvas transform
    public int minXOfMap = -350;
    public int maxXOfMap = 350;
    public int minYOfMap = -200;
    public int maxYOfMap = 200;
    public Slider timeSlider;
    public AudioSource gameOverYouLoseSoundPrefab;
    public AudioSource gameOverYouWinSoundPrefab;
    public AudioSource nextStageSoundPrefab;
    public AudioSource nextStageVoicePrefab;
    public AudioSource gameOverYouLoseVoicePrefab;
    public AudioSource gameOverYouWinVoicePrefab;


    private bool isRunning = false;
    private int currentStage = 0;
    private float startingGameTime; // to remember starting time for restart
    private float prevGameTime; //used to check for 1 second has passed or not since last time information is updated
    private int startingNumOfEnemies; // to remember starting enemy count for restart
    private PlayerHealth playerHealth;
    private PlayerInventory playerInventory;
    private PlayerShoot playerShoot;
    private EnemyManager enemyManager;
    private SlimeSpreeGameObjectManager gameObjectManager;
    private WeaponLoadOut weaponLoadOut;
    private LoadScene loadScene;
    private GameObject shownTitle = null; // not null if any title(stage, game over, you win) is shown
    private GameObject[] stageTitleObjects;
    private GameObject gameOverYouLoseTitleObject;
    private GameObject gameOverYouWinTitleObject;
    private bool isBossEnemyLaunched = false;
    private bool startGame = true; // not to delay before showing stage title at the beginning of the game

    void Awake()
    {
        enemyManager = GetComponent<EnemyManager>();
        gameObjectManager = gameObjectManagerObject.GetComponent<SlimeSpreeGameObjectManager>();
        loadScene = GetComponent<LoadScene>();
        if (playerObject != null)
        {
            playerHealth = playerObject.GetComponent<PlayerHealth>();
            playerInventory = playerObject.GetComponent<PlayerInventory>();
            playerShoot = playerObject.GetComponent<PlayerShoot>();
            weaponLoadOut = playerObject.GetComponent<WeaponLoadOut>();
        }
        stageTitleObjects = new GameObject[maxStages];
        for (int i = 0; i < stageTitlePrefabs.Length; i++)
        {
            stageTitleObjects[i] = CeateTitleObject(stageTitlePrefabs[i]);
        }
        gameOverYouLoseTitleObject = CeateTitleObject(gameOverYouLoseTitlePrefab);
        gameOverYouWinTitleObject = CeateTitleObject(gameOverYouWinTitlePrefab);
    }

    void Start()
    {
        // Debug.Log("GameController Start");
        startingGameTime = gameTime;
        startingNumOfEnemies = numOfEnemies;
        currentStage = 0;
        isRunning = false;
        prevGameTime = gameTime;
        OnTimeChanged?.Invoke((int)gameTime); // notify
        MoveToNextStage();
    }

    void Update()
    {
        if (isRunning)
        {
            gameTime -= Time.deltaTime;  // decrease game time
            if (gameTime <= 0f) // time's up
            {
                gameTime = 0f;
                // StaticAudioPlayer.Instance.PlaySound(gameOverYouLoaseSoundPrefab);
                // PauseAndShowTitle(gameOverYouLoseTitleObject);
                GameOverYouLose();
                // Debug.Log("Game Over! Time's up.");
            }
            else
            {
                if ((prevGameTime - gameTime) > 1.0f) // at least 1 second has passed since last update
                {
                    //timeText.text = "Time: " + (int)gameTime;
                    OnTimeChanged?.Invoke((int)gameTime); // notify
                    prevGameTime = gameTime;
                }
            }
        }
        else // game titles such as stage, "game over", or "you win" messages are shown
        {
            if (InputSystem.actions["Jump"].WasPressedThisFrame())
            {
                if (shownTitle != null)
                {
                    // Debug.Log("Title hidden on input");
                    Title.Hide(shownTitle);
                    if (shownTitle == gameOverYouLoseTitleObject || shownTitle == gameOverYouWinTitleObject)
                    {
                        RestartGame();
                    }
                    else  // stage title
                    {
                        Resume();
                    }
                    shownTitle = null;
                }
                return;
            }

        }
    }

    public bool IsRunning()
    {
        return isRunning;
    }

    public void RestartGame()
    {
        // Reset game state
        isRunning = false;
        gameTime = startingGameTime;
        numOfEnemies = startingNumOfEnemies;
        prevGameTime = gameTime;
        currentStage = 0;
        playerHealth.Reset();
        playerInventory.Reset();
        gameObjectManager.Reset();
        enemyManager.Reset();
        loadScene.Load("StartScene");
    }

    public void DestroyEnemy(GameObject enemy)
    {
        enemyManager.DestroyEnemy(enemy);
        // Debug.Log("Enemy defeated! Remaining enemies: " + enemyManager.GetCount());
        if (enemyManager.GetCount() <= 0)
        {
            if (currentStage == maxStages && isBossEnemyLaunched == false)
            {
                // create boss monster
                enemyManager.Create(1, higherStagePrefabs[higherStagePrefabs.Length - 1], playerObject, minXOfMap, minYOfMap, maxXOfMap, maxYOfMap);
                isBossEnemyLaunched = true;
            }
            else if (currentStage < maxStages)
            {
                MoveToNextStage();

            }
            else // player wins
            {
                GameOverYouWin();
            }

        }
    }

    public void Pause()
    {
        isRunning = false;
        Time.timeScale = 0f;
        // Debug.Log("Game Paused");
    }

    public void Resume()
    {
        isRunning = true;
        Time.timeScale = 1;
        // Debug.Log("Game Resumed");
    }

    // move to next stage. If the current stage is the last, show "You Win"
    private void MoveToNextStage()
    {
        // Debug.Log($"Advancing to Stage");
        currentStage++;
        if (currentStage <= maxStages) // move to next stage
        {
            // Debug.Log("All enemies defeated! Advancing to next stage with increase number of enemies.");
            //            numOfEnemies += increaseEnemiesPerStage;
            gameTime = startingGameTime;
            prevGameTime = gameTime;
            timeSlider.maxValue = startingGameTime;
            timeSlider.value = startingGameTime;
            OnTimeChanged?.Invoke((int)gameTime); // notify
            playerObject.transform.position = Vector3.zero;
            playerObject.transform.rotation = Quaternion.identity;
            weaponLoadOut.Reset();
            playerHealth.Reset();
            //gamePrefabManager.Reset();
            StaticAudioPlayer.Instance.PlaySound(nextStageVoicePrefab);
            StaticAudioPlayer.Instance.PlaySound(nextStageSoundPrefab);
            PauseAndShowTitle(stageTitleObjects[currentStage - 1]); // show stage title
            startGame = false;
        }
        else // Player wins
        {
            //PauseAndShowTitle(gameOverYouWinTitleObject);
            GameOverYouWin();
        }
        gameObjectManager.Reset();
        for (int i = 0; i < enemyPrefabs.Length; i++)
        {
            enemyManager.Create(numOfEnemies / enemyPrefabs.Length, enemyPrefabs[i], playerObject, minXOfMap, minYOfMap, maxXOfMap, maxYOfMap);
        }
        if (higherStagePrefabs != null && currentStage > 0)  // second stage or higher
        {
            for (int i = 0; i < currentStage - 1 && i < higherStagePrefabs.Length - 1; i++)
            {
                //print("Adding higher stage enemy prefab");
                enemyManager.Create(increaseEnemiesPerStage, higherStagePrefabs[i], playerObject, minXOfMap, minYOfMap, maxXOfMap, maxYOfMap);
            }
        }
        gameObjectManager.Create(minXOfMap, minYOfMap, maxXOfMap, maxYOfMap,
                            numOfCoinItems, numOfHeartItems, numOfAmmoItems, numOfChocolateWalls,
                            numOfSodaFountains);
    }

    public void GameOverYouLose()
    {
        StaticAudioPlayer.Instance.PlaySound(gameOverYouLoseVoicePrefab);
        StaticAudioPlayer.Instance.PlaySound(gameOverYouLoseSoundPrefab);

        PauseAndShowTitle(gameOverYouLoseTitleObject);
    }

    public void GameOverYouWin()
    {
        StaticAudioPlayer.Instance.PlaySound(gameOverYouWinVoicePrefab);
        StaticAudioPlayer.Instance.PlaySound(gameOverYouWinSoundPrefab);
        //PauseAndShowTitleForGameOver(gameOverYouWinTitleObject);
        PauseAndShowTitle(gameOverYouWinTitleObject);
    }

    public void PauseAndShowTitle(GameObject titleObject)
    {
        shownTitle = titleObject;
        if (startGame)
        {
            Pause();
            Title.Show(shownTitle);
        }
        else
        {
//            shownTitle = titleObject;
            // Start the coroutine to delay showing the title so particle system can be seen
            StartCoroutine(DelayToShowParticleSystemAndShowTitle(1f));            
        }
    }

    IEnumerator DelayToShowParticleSystemAndShowTitle(float delayTime)
    {
        isRunning = false;
        yield return new WaitForSeconds(delayTime); // Pause for 'delayTime' seconds
        Pause();
        Title.Show(shownTitle);
    }
    
    private GameObject CeateTitleObject(GameObject titlePrefab)
    {
        if (titlePrefab != null)
        {
            GameObject titleObject = Instantiate(titlePrefab, Vector2.zero, Quaternion.identity);
            titleObject.transform.SetParent(canvasTransform, false);
            titleObject.SetActive(false);
            return titleObject;
        }
        return null;
    }
}