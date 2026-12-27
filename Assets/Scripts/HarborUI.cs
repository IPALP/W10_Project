using System.Security.Cryptography;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HarborUI : MonoBehaviour
{
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private TMP_Text cargoText;
    [SerializeField] private Button upgradeButton;
    [SerializeField] private TMP_Text upgradeLabel;
    [SerializeField] private BoatController boat;
    [SerializeField] private int upgradeCost = 30;
    [SerializeField] private float accelerationBonus = 4f;

    private bool upgradeBought;
    private void Start()
    {
        GameManager.Instance.Changed += Refresh;
        upgradeButton.onClick.AddListener(BuyUpgrade);
        Refresh();
    }
    private void OnDestroy()
    {
        if(GameManager.Instance != null)
        {
            GameManager.Instance.Changed -=Refresh;
        }
    }
    private void Refresh()
    {
        int coins = GameManager.Instance.Coins;
        coinsText.text = $"Coins: {coins}";
        cargoText.text = GameManager.Instance.HasCargo?"Deliver the crate to the red dock":"Pick up a crate at the green dock";

        upgradeButton.interactable = !upgradeBought && coins >= upgradeCost;
        upgradeLabel.text = upgradeBought ? "Engine upgraded" : $"Faster engine: {upgradeCost} coins";
    }
    private void BuyUpgrade()
    {
        if(upgradeBought || !GameManager.Instance.TrySpend(upgradeCost)) return;

        upgradeBought = true;
        boat.UpgradeEngine(accelerationBonus);
        Refresh();
    }
}