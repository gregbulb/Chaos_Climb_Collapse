using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject Player;
    public GameObject DashIndicator;
    public GameObject DashIReadyFX;
    public MainUI mainUIScript;

    public bool isPaused = false;


    private bool gameWon = false;

    public GameObject TimeManParticle;
    public float SpeedUpTimeStep = 1.3f;
    public float SlowdownTimeStep = 0.65f;
   
    private float TimeScale;


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TimeScale = Time.timeScale;
    }

    // Update is called once per frame
    void Update()
    {
        /*if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                Resume();
            else
                Pause();
        }

        if (!gameWon)
        {
            StartCoroutine(EndResult());
            gameWon = true;
        }*/
    }

    IEnumerator EndResult()
    {
        //gameEndUI.SetActive(true);
        PauseTime();

        yield return new WaitForSecondsRealtime(3f);

    }

    public void GameOver()
    {
        StartCoroutine(Death());
    }

    IEnumerator Death()
    {
        //gameOverUI.SetActive(true);
        PauseTime();

        yield return new WaitForSecondsRealtime(3f);

    }

    public void Pause()
    {
        Time.timeScale = 0f;
        isPaused = true;
        //pauseUI.SetActive(true);
    }

    public void Resume()
    {
        Time.timeScale = 1f;
        isPaused = false;
        //pauseUI.SetActive(false);
    }

    public void PauseTime()
    {
        Time.timeScale = 0.0f;
        Cursor.lockState = CursorLockMode.None;
    }

    public void UnPauseTime()
    {

        Time.timeScale = TimeScale;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void ChangeTime(bool isSpeedup)
    {
        Instantiate(TimeManParticle, Player.transform.position, transform.rotation);
        if (isSpeedup)
        {
            StartCoroutine(ChangeTimeStep(SpeedUpTimeStep));
        }
        else if (!isSpeedup)
        {
            StartCoroutine(ChangeTimeStep(SlowdownTimeStep));
        }
    }

    IEnumerator ChangeTimeStep(float TimeStep)
    {
        Time.timeScale = TimeStep;
        yield return new WaitForSeconds(5f);
        Time.timeScale = TimeScale;
    }


}
