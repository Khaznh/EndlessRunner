using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GamePlayManager : Singleton<GamePlayManager>
{
    [SerializeField] private GameObject powerUpSpawnPos;

    [SerializeField] private GameObject powerUpPrefab;
    [SerializeField] private List<Sprite> powerUpSprites;

    [SerializeField] private TextMeshProUGUI coinText;
    [SerializeField] private TextMeshProUGUI highscoreText;
    [SerializeField] private TextMeshProUGUI scoreText;

    private bool isMagnetActive = false;
    private bool isShieldActive = false;
    private bool isSpeedActive = false;

    private GameObject magnetPopUp;
    private GameObject shieldPopUp;
    private GameObject speedPopUp;

    public int score = 0;
    public int multi = 1;
    public int highScore;
    public int coinInMatch = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerPowerUp.Instance.OnMagnet += HandleMagnetPopUp;
        PlayerPowerUp.Instance.OnShield += HandleShieldPopUp;
        PlayerPowerUp.Instance.OnSpeed += HandleSpeedPopUp;
    }

    // Update is called once per frame
    void Update()
    {
        ShowData();
    }

    public void OnEnable()
    {
        highScore = PlayerPrefs.GetInt("Highscore", 0);
    }

    private void OnDisable()
    {
        PlayerPowerUp.Instance.OnMagnet -= HandleMagnetPopUp;
        PlayerPowerUp.Instance.OnShield -= HandleShieldPopUp;
        PlayerPowerUp.Instance.OnSpeed -= HandleSpeedPopUp;
    }

    private void ShowData()
    {
        if (coinText == null || highscoreText == null || scoreText == null)
        {
            return;
        }

        coinText.text = coinInMatch.ToString();
        scoreText.text = score.ToString();

        if (highScore > score)
        {
            highscoreText.text = highScore.ToString();
        } else
        {
            highscoreText.text = score.ToString();
        }
    }

    private void HandleShieldPopUp(bool status)
    {
        if (status && !isShieldActive)
        {
            SpawnShieldPopUp();
            isShieldActive = true;
        }
        else if (!status)
        {
            isShieldActive = false;
            Destroy(shieldPopUp);
        }
    }

    private void HandleMagnetPopUp(bool status)
    {
        if (status && !isMagnetActive)
        {
            SpawnMagnetPopUp();
            isMagnetActive = true;
        }
        else if (!status)
        {
            isMagnetActive = false;
            Destroy(magnetPopUp);
        }
    }

    private void HandleSpeedPopUp(bool status)
    {
        if (status && !isSpeedActive)
        {
            SpawnSpeedPopUp();
            isSpeedActive = true;
        }
        else if (!status)
        {
            isSpeedActive = false;
            Destroy(speedPopUp);
        }
    }

    public void SpawnMagnetPopUp()
    {
        magnetPopUp = Instantiate(powerUpPrefab, powerUpSpawnPos.transform.position, Quaternion.identity);
        magnetPopUp.transform.SetParent(powerUpSpawnPos.transform);
        magnetPopUp.transform.Find("PowerImg").Find("Image").GetComponent<Image>().sprite = powerUpSprites[2];
    }

    public void SpawnShieldPopUp()
    {
        shieldPopUp = Instantiate(powerUpPrefab, powerUpSpawnPos.transform.position, Quaternion.identity);
        shieldPopUp.transform.SetParent(powerUpSpawnPos.transform);
        shieldPopUp.transform.Find("PowerImg").Find("Image").GetComponent<Image>().sprite = powerUpSprites[0];
    }

    public void SpawnSpeedPopUp()
    {
        speedPopUp = Instantiate(powerUpPrefab, powerUpSpawnPos.transform.position, Quaternion.identity);
        speedPopUp.transform.SetParent(powerUpSpawnPos.transform);
        speedPopUp.transform.Find("PowerImg").Find("Image").GetComponent<Image>().sprite = powerUpSprites[1];
    }

    public void AddCoin()
    {
        coinInMatch++;
    }
}
