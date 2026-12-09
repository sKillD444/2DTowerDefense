using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("UI")]
    public int money = 100;
    public int currentMoney;
    public TextMeshProUGUI moneyText;

    public GameObject btnStart;
    public EnemySpawn enemySpawner;

    public int HP = 3;
    public int currentHP;
    public GameObject HPPrefab;
    public Transform HPContainer;
    private List<GameObject> heartIcons = new List<GameObject>();

    public GameObject gameOverUI;
    public GameObject winUI;

    private bool isOver = false;
    private int enemyCount = 0;
    private bool allWavesCompleted = false;

    private void Awake()
    {
        instance = this;
        Time.timeScale = 1f;
    }

    private void Start()
    {
        currentMoney = money;
        currentHP = HP;

        spawnHeart();
        UpdateHPUI();
        UpdateMoneyUI();

        if (gameOverUI != null)
        {
            gameOverUI.SetActive(false);
        }
        if (winUI!=null)
        {
            winUI.SetActive(false);
        }
    }

    public void StartGame()
    {
        if (enemySpawner != null)
        {
            enemySpawner.StartWaves();
        }
        if (btnStart != null)
        {
            btnStart.SetActive(false);
        }
    }

    public bool spendMoney(int amount)
    {
        if (currentMoney < amount)
        {
            return false;
        }
        currentMoney -= amount;
        UpdateMoneyUI();
        return true;
    }

    public void AddMoney(int amount)
    {
        currentMoney += amount;
        UpdateMoneyUI();
    }

    public void TakeDamage(int amount)
    {
        if (isOver) return;

        currentHP -= amount;
        if (currentHP < 0) currentHP = 0;
        UpdateHPUI();

        if (currentHP <= 0)
        {
            GameOver();
        }
    }

    private void UpdateMoneyUI()
    {
        if (moneyText != null)
        {
            moneyText.text = currentMoney.ToString();
        }
    }

    public void EnemySpawn()
    {
        enemyCount++;
    }

    public void EnemyDefeated()
    {
        enemyCount--;
        checkWin();
    }

    public void OnAllWavesCompleted()
    {
        allWavesCompleted = true;
        checkWin();
    }

    private void checkWin()
    {
        if (!isOver && allWavesCompleted && enemyCount <= 0 && currentHP > 0)
        {
            WinGame();
        }
    }

    private void WinGame()
    {
        if (HPPrefab == null || HPContainer == null) return;

        foreach (Transform child in HPContainer)
        {
            Destroy(child.gameObject);
        }
        heartIcons.Clear();

        isOver = true;
        if (winUI != null)
        {
            winUI.SetActive(true);
        }
        Time.timeScale = 0f;
    }

    private void GameOver()
    {
        if (HPPrefab == null || HPContainer == null) return;

        foreach (Transform child in HPContainer)
        {
            Destroy(child.gameObject);
        }
        heartIcons.Clear();

        isOver = true;
        if (gameOverUI != null)
        {
            gameOverUI.SetActive(true);
        }
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadSceneByName(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    private void spawnHeart()
    {
        if (HPPrefab == null || HPContainer == null) return;

        foreach (Transform child in HPContainer)
        {
            Destroy(child.gameObject);
        }
        heartIcons.Clear();

        for (int i = 0; i < HP; i++)
        {
            GameObject heart = Instantiate(HPPrefab, HPContainer);
            heartIcons.Add(heart);
        }
    }

    private void UpdateHPUI()
    {
        for (int i = 0; i < heartIcons.Count; i++)
        {

            heartIcons[i].SetActive(i < currentHP);
        }
    }
}
