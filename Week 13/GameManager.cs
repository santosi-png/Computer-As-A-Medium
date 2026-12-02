using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public class GameManager : MonoBehaviour
{
    public GameObject playerPrefab;
    public GameObject enemyOnePrefab;
    public GameObject cloudPrefab;
    public GameObject gameOverText;
    public GameObject restartText;
    public GameObject powerupPrefab;
    public GameObject shieldPowerupPrefab;
    public GameObject audioPlayer;

    public AudioClip powerupSound;
    public AudioClip powerdownSound;

    private AudioSource audioSource;

    public TextMeshProUGUI livesText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI powerupText;

    public float horizontalScreenSize;
    public float verticalScreenSize;

    public int score;
    public int cloudMove;

    private bool gameOver;

    void Start()
    {
        horizontalScreenSize = 10f;
        verticalScreenSize = 6.5f;
        score = 0;
        cloudMove = 1;
        gameOver = false;

        if (audioPlayer != null)
        {
            audioSource = audioPlayer.GetComponent<AudioSource>();
        }

        if (audioSource == null)
        {
            Debug.LogError("AudioSource is missing from Audio Player!");
        }

        AddScore(0);

        Instantiate(playerPrefab, transform.position, Quaternion.identity);

        CreateSky();

        InvokeRepeating("CreateEnemy", 1, 3);

        StartCoroutine(SpawnPowerup());
        StartCoroutine(SpawnShieldPowerup());

        powerupText.text = "No powerups yet!";
    }

    void Update()
    {
        if (gameOver && Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    void CreateEnemy()
    {
        Instantiate(enemyOnePrefab,
            new Vector3(
                Random.Range(-horizontalScreenSize, horizontalScreenSize) * 0.9f,
                verticalScreenSize, 0),
            Quaternion.Euler(180, 0, 0));
    }

    void CreatePowerup()
    {
        Instantiate(powerupPrefab,
            new Vector3(
                Random.Range(-horizontalScreenSize * 0.8f, horizontalScreenSize * 0.8f),
                Random.Range(-verticalScreenSize * 0.8f, verticalScreenSize * 0.8f),
                0),
            Quaternion.identity);
    }

    void CreateShieldPowerup()
    {
        Instantiate(shieldPowerupPrefab,
            new Vector3(
                Random.Range(-horizontalScreenSize * 0.8f, horizontalScreenSize * 0.8f),
                Random.Range(-verticalScreenSize * 0.8f, verticalScreenSize * 0.8f),
                0),
            Quaternion.identity);
    }

    void CreateSky()
    {
        for (int i = 0; i < 30; i++)
        {
            Instantiate(cloudPrefab,
                new Vector3(
                    Random.Range(-horizontalScreenSize, horizontalScreenSize),
                    Random.Range(-verticalScreenSize, verticalScreenSize),
                    0),
                Quaternion.identity);
        }
    }

    public void ManagePowerupText(int powerupType)
    {
        switch (powerupType)
        {
            case 1:
                powerupText.text = "Speed!";
                break;

            case 2:
                powerupText.text = "Double Weapon!";
                break;

            case 3:
                powerupText.text = "Triple Weapon!";
                break;

            case 4:
                powerupText.text = "Shield!";
                break;

            default:
                powerupText.text = "No powerups yet!";
                break;
        }
    }

    IEnumerator SpawnPowerup()
    {
        float spawnTime = Random.Range(3, 5);

        yield return new WaitForSeconds(spawnTime);

        CreatePowerup();

        StartCoroutine(SpawnPowerup());
    }

    IEnumerator SpawnShieldPowerup()
    {
        float spawnTime = Random.Range(8, 12);

        yield return new WaitForSeconds(spawnTime);

        CreateShieldPowerup();

        StartCoroutine(SpawnShieldPowerup());
    }

    public void PlaySound(int whichSound)
    {
        if (audioSource == null)
        {
            Debug.LogError("AudioSource is not assigned!");
            return;
        }

        switch (whichSound)
        {
            case 1:
                if (powerupSound != null)
                {
                    audioSource.PlayOneShot(powerupSound);
                }
                break;

            case 2:
                if (powerdownSound != null)
                {
                    audioSource.PlayOneShot(powerdownSound);
                }
                break;
        }
    }

    public void AddScore(int earnedScore)
    {
        score = score + earnedScore;
        scoreText.text = "Score: " + score;
    }

    public void ChangeLivesText(int currentLives)
    {
        livesText.text = "Lives: " + currentLives;
    }

    public void GameOver()
    {
        gameOverText.SetActive(true);
        restartText.SetActive(true);

        gameOver = true;

        CancelInvoke();

        cloudMove = 0;
    }
}