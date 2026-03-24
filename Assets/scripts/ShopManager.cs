using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class CarItem
{
    public string carName;
    public int carPrice;
    public GameObject carImageObj; 
}

public class ShopManager : MonoBehaviour
{
    [Header("Panels ")]
    public GameObject shopPanel;
    public GameObject mainMenuPanel;

    [Header("Car Data ")]
    public CarItem[] cars; 
    private int currentCarIndex = 0;

    [Header("UI Elements ")]
    public TextMeshProUGUI carNameText;
    public TextMeshProUGUI carPriceText;
    public TextMeshProUGUI totalCoinsText;
    public Button buyButton;
    public Button selectButton;
    public Button nextButton;
    public Button prevButton;
    private int playerCoins;

    void Start()
    {
        currentCarIndex = 0; 
        
        playerCoins = PlayerPrefs.GetInt("PlayerCoins", 1000); 
        PlayerPrefs.SetInt("CarUnlocked_0", 1);

        foreach(var car in cars) car.carImageObj.SetActive(false);

        UpdateShopUI();
    }

    public void NextCar()
    {
        if (currentCarIndex < cars.Length - 1)
        {
            cars[currentCarIndex].carImageObj.SetActive(false);
            currentCarIndex++;
            UpdateShopUI();
        }
    }

    public void PreviousCar()
    {
        if (currentCarIndex > 0)
        {
            cars[currentCarIndex].carImageObj.SetActive(false);
            currentCarIndex--;
            UpdateShopUI();
        }
    }

    public void BuyCar()
    {
        int price = cars[currentCarIndex].carPrice;
        if (playerCoins >= price)
        {
            playerCoins -= price;
            PlayerPrefs.SetInt("PlayerCoins", playerCoins);
            PlayerPrefs.SetInt("CarUnlocked_" + currentCarIndex, 1);
            UpdateShopUI();
        }
    }

    public void SelectCar()
    {
        PlayerPrefs.SetInt("SelectedCar", currentCarIndex);
        
        mainMenuPanel.SetActive(true);
        shopPanel.SetActive(false);
        
        Debug.Log(cars[currentCarIndex].carName + " Selected & Returning to Menu");
    }

    void UpdateShopUI()
    {
        totalCoinsText.text = "Coins: " + playerCoins;
        carNameText.text = cars[currentCarIndex].carName;
        cars[currentCarIndex].carImageObj.SetActive(true);


        prevButton.gameObject.SetActive(currentCarIndex != 0);
        nextButton.gameObject.SetActive(currentCarIndex != cars.Length - 1);

        bool isUnlocked = PlayerPrefs.GetInt("CarUnlocked_" + currentCarIndex, 0) == 1;

        if (isUnlocked)
        {
            buyButton.gameObject.SetActive(false);
            selectButton.gameObject.SetActive(true);
            carPriceText.text = "Owned";
        }
        else
        {
            buyButton.gameObject.SetActive(true);
            selectButton.gameObject.SetActive(false);
            carPriceText.text = "$" + cars[currentCarIndex].carPrice;
        }
    }
}