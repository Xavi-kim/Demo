using UnityEngine;
using TMPro;

public class CoinsUI : MonoBehaviour
{
    public TextMeshProUGUI coinsText;

    void Start()
    {
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnCoinsChanged += UpdateText;
            UpdateText(CurrencyManager.Instance.coins);
        }
    }

    void OnDestroy()
    {
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnCoinsChanged -= UpdateText;
        }
    }

    void UpdateText(int coins)
    {
        coinsText.text = "À‡ÔÍË: " + coins;
    }
}