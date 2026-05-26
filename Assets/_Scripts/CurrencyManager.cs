using UnityEngine;
using System;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance;

    public event Action<int> OnCoinsChanged;

    public int coins;
    private float timer;

    private const string CoinsKey = "Coins";

    void Awake()
    {
        Instance = this;
        coins = PlayerPrefs.GetInt(CoinsKey, 0);
        OnCoinsChanged?.Invoke(coins);
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 1f)
        {
            timer = 0f;
            AddIncomePerSecond();
        }
    }

    void AddIncomePerSecond()
    {
        AnimalView[] animals = FindObjectsByType<AnimalView>();

        float income = 0f;

        foreach (AnimalView animal in animals)
        {
            if (animal.data != null)
            {
                income += animal.data.pawsPerSecond;
            }
        }

        AddCoins(Mathf.FloorToInt(income));
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        PlayerPrefs.SetInt(CoinsKey, coins);
        PlayerPrefs.Save();

        OnCoinsChanged?.Invoke(coins);
    }

    public bool SpendCoins(int amount)
    {
        if (coins < amount)
        {
            return false;
        }

        coins -= amount;
        PlayerPrefs.SetInt(CoinsKey, coins);
        PlayerPrefs.Save();

        OnCoinsChanged?.Invoke(coins);
        return true;
    }
}