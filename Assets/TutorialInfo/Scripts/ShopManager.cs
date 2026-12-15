using TMPro;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public static ShopManager instance;

    [SerializeField] private GameObject shopPanel;
    [SerializeField] private GameObject confirmPopup;
    [SerializeField] private GameObject getItemPopup;
    [SerializeField] private GameObject maxFishingGradePopup;
    [SerializeField] private GameObject notEnoughCoinPopup;

    [SerializeField] private TMP_Text confirmText;
    [SerializeField] private TMP_Text getItemText;
    [SerializeField] private TMP_Text maxFishingGradeText;
    [SerializeField] private TMP_Text notEnoughCoinText;

    [SerializeField] private Item[] items;
    [SerializeField] private TMP_Text normalBaitPriceText;
    [SerializeField] private TMP_Text rareBaitPriceText;
    [SerializeField] private TMP_Text fishingRodPriceText;

    private Item currentItem;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shopPanel.SetActive(false);
        
        HidePopups();

        // 아이템 가격 세팅
        normalBaitPriceText.text = items[(int)ItemType.NormalBait].price.ToString();
        rareBaitPriceText.text = items[(int)ItemType.RareBait].price.ToString();
        fishingRodPriceText.text = items[(int)ItemType.FishingRod].price.ToString();
    }

    // 상점 열기, Onclick 에 연결
    public void OpenShop()
    {
        shopPanel.SetActive(true);
    }

    // 상점 닫기, OnClick 에 연결
    public void CloseShop()
    {
        shopPanel.SetActive(false);
        
        HidePopups();
    }

    // 일반 미끼 구매 창 띄우기, OnClick 에 연결
    public void TouchNormalBait()
    {
        currentItem = items[(int)ItemType.NormalBait];
        ShowConfirmPopup();
    }

    // 희귀 미끼 구매 창 띄우기, OnClick 에 연결
    public void TouchRareBait()
    {
        currentItem = items[(int)ItemType.RareBait];
        ShowConfirmPopup();
    }
    
    // 낚싯대 구매 창 띄우기, OnClick 에 연결
    public void TouchFishingRod()
    {
        currentItem = items[(int)ItemType.FishingRod];
        ShowConfirmPopup();
    }
    
    // 팝업 창 모두 숨김
    public void HidePopups()
    {
        confirmPopup.SetActive(false);
        getItemPopup.SetActive(false);
        maxFishingGradePopup.SetActive(false);
        notEnoughCoinPopup.SetActive(false);
    }

    // 구매 여부 확인 메시지 출력
    public void ShowConfirmPopup()
    {
        if (confirmText != null)
        {
            confirmText.text = $"{currentItem.name} 을(를)\n{currentItem.price} 코인으로 살까냥?";
        }

        confirmPopup.SetActive(true);
    }

    // 구매 확정, OnClick 에 연결
    public void TryPurchase()
    {   
        // 낚싯대 등급 epic 이면 구매 취소
        FishingRodGrade currentFishingRodGrade = FishingManager.instance.currentFishingRodGrade;
        if (currentFishingRodGrade == FishingRodGrade.Epic && currentItem.type == ItemType.FishingRod)
        {
            confirmPopup.SetActive(false);
            ShowMaxFishingRodGradePopup();

            return;
        }

        int currentCoin = FishingManager.instance.coinCount;

        if (currentCoin >= currentItem.price)
        {
            ConfirmPurchase(currentItem);
            confirmPopup.SetActive(false);
        }
        else
        {
            confirmPopup.SetActive(false);
            ShowNotEnoughCoinPopup();
        }
    }

    public void ConfirmPurchase(Item item)
    {
        FishingManager.instance.spendCoin(item.price);

        if (item.type == ItemType.NormalBait)
        {
            FishingManager.instance.AcquireNormalBait();
        }
        else if(item.type == ItemType.RareBait)
        {
            FishingManager.instance.AcquireRareBait();
        }
        // 낚싯대 업그레이드
        else if (item.type == ItemType.FishingRod)
        {
            FishingManager.instance.UpgradeFishingRod();
        }

        ShowGetItemPopup();

        Debug.Log($"{currentItem.name} 구매 완료!");
    }

    // 구매 취소
    public void CancelPurchase()
    {
        confirmPopup.SetActive(false);
    }

    // 아이템 획득 메시지 출력
    public void ShowGetItemPopup()
    {
        if (getItemText != null)
        {
            getItemText.text = $"{currentItem.name} 구매 완료!";
        }

        getItemPopup.SetActive(true);
    }

    // 아이템 획득 메시지 숨김, OnClick 에 연결
    public void HideGetItemPopup()
    {
        getItemPopup.SetActive(false);
    }
    
    // 낚싯대 등급 최대 메시지 출력
    public void ShowMaxFishingRodGradePopup()
    {
        if (maxFishingGradeText != null)
        {
            maxFishingGradeText.text = "낚싯대가 최고 등급이다냥!";
        }

        maxFishingGradePopup.SetActive(true);
    }

    // 낚싯대 등급 최대 메시지 숨김, OnClick 에 연결
    public void HideMaxFishingRodGradePopup()
    {
        maxFishingGradePopup.SetActive(false);
    }

    // 코인 부족 메시지 출력
    public void ShowNotEnoughCoinPopup()
    {
        if (notEnoughCoinText != null)
        {
            notEnoughCoinText.text = "코인이 부족하다냥...";
        }

        notEnoughCoinPopup.SetActive(true);
    }

    // 코인 부족 메시지 숨김, OnClick 에 연결
    public void HideNotEnoughCoinPopup()
    {
        notEnoughCoinPopup.SetActive(false);
    }
}
