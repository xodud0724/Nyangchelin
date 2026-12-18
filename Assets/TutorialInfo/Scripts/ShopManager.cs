using TMPro;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public static ShopManager instance;

    // 상점 보여주는 shop panel, 다른 곳 터치를 막아주는 dim panel
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private GameObject dimPanel3;

    [SerializeField] private GameObject confirmPopup;
    [SerializeField] private GameObject getItemPopup;
    [SerializeField] private GameObject maxRareBaitPopup;
    [SerializeField] private GameObject maxFishingGradePopup;
    [SerializeField] private GameObject notEnoughCoinPopup;

    [SerializeField] private TMP_Text confirmText;
    [SerializeField] private TMP_Text getItemText;
    [SerializeField] private TMP_Text maxRareBaitText;
    [SerializeField] private TMP_Text maxFishingGradeText;
    [SerializeField] private TMP_Text notEnoughCoinText;

    [SerializeField] private Item[] items;
    [SerializeField] private TMP_Text rareBaitPriceText;
    [SerializeField] private TMP_Text hpPotionPriceText;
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
        rareBaitPriceText.text = items[(int)ItemType.RareBait].price.ToString();
        hpPotionPriceText.text = items[(int)ItemType.HpPotion].price.ToString();
        fishingRodPriceText.text = items[(int)ItemType.FishingRod].price.ToString();
    }

    // 상점 열기, Onclick 에 연결
    public void OpenShop()
    {
        SoundEffectManager.instance.PlayFootprint();

        dimPanel3.SetActive(true);
        shopPanel.SetActive(true);
    }

    // 상점 닫기, OnClick 에 연결
    public void CloseShop()
    {
        HidePopups();

        shopPanel.SetActive(false);
        dimPanel3.SetActive(false);
    }

    // 희귀 미끼 구매 창 띄우기, OnClick 에 연결
    public void TouchRareBait()
    {
        SoundEffectManager.instance.PlayClick();

        currentItem = items[(int)ItemType.RareBait];
        ShowConfirmPopup();
    }

    // 체력 물약 구매 창 띄우기, OnClick 에 연결
    public void TouchHpPotion()
    {
        SoundEffectManager.instance.PlayClick();

        currentItem = items[(int)ItemType.HpPotion];
        ShowConfirmPopup();
    }
    
    // 낚싯대 구매 창 띄우기, OnClick 에 연결
    public void TouchFishingRod()
    {
        SoundEffectManager.instance.PlayClick();
        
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
        SoundEffectManager.instance.PlayYes();

        // 희귀 미끼 구매한 상태라면 구매 취소
        bool hasPurchased = FishingManager.instance.hasPurchasedRareBait;
        if (currentItem.type == ItemType.RareBait && hasPurchased)
        {
            confirmPopup.SetActive(false);
            ShowMaxRareBaitPopup();

            return;
        }

        // 낚싯대 등급 epic 이면 구매 취소
        FishingRodGrade currentFishingRodGrade = FishingManager.instance.currentFishingRodGrade;
        if (currentItem.type == ItemType.FishingRod && currentFishingRodGrade == FishingRodGrade.Epic)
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

        // 희귀 먹이 적용
        if (item.type == ItemType.RareBait)
        {
            FishingManager.instance.AcquireBait();
        }
        // 체력 회복
        else if (item.type == ItemType.HpPotion)
        {
            FishingManager.instance.Heal();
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
        SoundEffectManager.instance.PlayFootprint();

        getItemPopup.SetActive(false);
    }
    
    // 희귀 미끼 구매 이력 메시지 출력
    public void ShowMaxRareBaitPopup()
    {
        if (maxRareBaitText != null)
        {
            maxRareBaitText.text = "이미 구매했다냥!";
        }

        maxRareBaitPopup.SetActive(true);
    }

    // 희귀 미끼 구매 이력 메시지 숨김, OnClick 에 연결
    public void HideMaxRareBaitPopup()
    {
        SoundEffectManager.instance.PlayFootprint();

        maxRareBaitPopup.SetActive(false);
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
        SoundEffectManager.instance.PlayFootprint();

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
        SoundEffectManager.instance.PlayFootprint();

        notEnoughCoinPopup.SetActive(false);
    }
}
