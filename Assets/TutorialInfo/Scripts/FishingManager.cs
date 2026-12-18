using System.Collections;
using TMPro;
using UnityEngine;

public class FishingManager : MonoBehaviour
{
    public static FishingManager instance;

    // 일시 정지, 환경 설정
    public GameObject pauseButton;
    public GameObject settingButton;

    // 낚시 진행 중 필요한 UI
    public GameObject startFishingButton;
    public GameObject shopButton;

    // 미끼 부족
    public GameObject notEnoughBaitPopup;
    public TMP_Text notEnoughBaitText;

    public ResultImageSpawner resultImageSpawner;

    // 게임 종료 시 최종 점수 출력
    public GameObject resultPanel;

    public Gauge gauge;
    public Fish fish;
    public FishData fishData;
    public FishData.FishInfo fishInfo;
    public TugOfWar tugOfWar;
    public NoteSpawner noteSpawner;
    public BGM bgm;

    // 낚싯대 설정
    [SerializeField] private SpriteRenderer fishingRodRenderer;
    [SerializeField] private Sprite[] fishingRodSprites;
    public FishingRodGrade currentFishingRodGrade = FishingRodGrade.Normal;

    public TMP_Text baitCountText;
    public TMP_Text hpText;
    public TMP_Text coinCountText;
    public TMP_Text scoreText;
    public TMP_Text finalScoreText;
    
    public int baitCount;
    public int hp;
    public int coinCount;
    public int score;
    public int finalScore;

    // 각종 bool 변수
    public bool hasStarted = false;
    public bool hasPurchasedRareBait = false;


    void Awake()
    {
        instance = this;
    }

    void OnEnable()
    {
        if (hasStarted)
        {
            Init();
        }
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hasStarted = true;
        Init();
    }

    // 낚시 시작 상태로
    public void Init()
    {
        // 값 초기화
        baitCount = GameConfiguration.MaxBait;
        hp = GameConfiguration.MaxHp;
        coinCount = GameConfiguration.StartCoin;
        score = GameConfiguration.StartScore;
        
        UpdateUI();

        // 각종 panel 닫기
        PauseManager.instance.ClosePauseMenu();
        SettingsManager.instance.CloseSettings();
        resultPanel.SetActive(false);

        // 낚시 상태 초기화
        ResetFishing();
        ResetFishingRod();
    }

    // 낚시 대기 상태로
    public void ResetFishing()
    {
        gauge.gameObject.SetActive(false);

        SetButtons(true);
        
        hasPurchasedRareBait = false;
    }

    // 낚시 시작 상태로 OnCllick 에 연결
    public void StartFishing()
    {
        SoundEffectManager.instance.PlayFootprint();

        // 미끼 개수 부족한 경우
        if (baitCount <= 0)
        {
            ShowNotEnoughBaitPopup();

            return;
        }

        SetButtons(false);

        UseBait();

        // 미끼 등급에 따라 gauge 폭 조정
        if (hasPurchasedRareBait)
        {
            gauge.targetWidth1 = 30f;
            gauge.targetWidth2 = 24f;
            
        }
        else
        {
            gauge.targetWidth1 = 20f;
            gauge.targetWidth2 = 16f;
        }

        gauge.gameObject.SetActive(true);
        gauge.Begin();
    }
    
    // 미끼 부족 메시지 출력
    public void ShowNotEnoughBaitPopup()
    {
        if (notEnoughBaitText != null)
        {
            notEnoughBaitText.text = "미끼가 부족하다냥...";
        }

        notEnoughBaitPopup.SetActive(true);
    }

    // 미끼 부족 메시지 숨김, OnClick 에 연결
    public void HideNotEnoughBaitPopup()
    {
        notEnoughBaitPopup.SetActive(false);
    }

    // gauge 결과 등급에 맞는 물고기와 줄다리기 시작
    public void SetTimingResult(TapGrade grade)
    {
        Debug.Log($"{(int)grade} 스타 급의 물고기가 느껴진다!");

        SoundEffectManager.instance.PlayBite();

        // grade 등급 물고기 중 랜덤 info 반환
        fishInfo = fishData.GetRandomInfo(grade);
        fish.Spawn(fishInfo);

        // 물고기 grade 에 따라 변수 5개 조정
        if (grade == TapGrade.Perfect)
        {
            noteSpawner.slotCount = 8;
            noteSpawner.slotLength = 30f / bgm.rhythmBGMs[0].bpm;
            noteSpawner.maxNoteCount = 7;
        }
        else if (grade == TapGrade.Good)
        {
            noteSpawner.slotCount = 4;
            noteSpawner.slotLength = 60f / bgm.rhythmBGMs[0].bpm;
            noteSpawner.maxNoteCount = 4;
        }
        else if (grade == TapGrade.Bad)
        {
            noteSpawner.slotCount = 4;
            noteSpawner.slotLength = 60f / bgm.rhythmBGMs[0].bpm;
            noteSpawner.maxNoteCount = 4;
        }

        StartCoroutine(ShowResultAndStartTug(grade));
    }

    public IEnumerator ShowResultAndStartTug(TapGrade grade)
    {
        resultImageSpawner.SpawnResultImage(grade);

        // 1초 대기
        yield return new WaitForSeconds(1f);

        // 줄다리기 시작
        tugOfWar.Begin(fishInfo, grade);
    }

    public void FinishFishing(GameEndReason reason)
    {
        StopAllCoroutines();
        tugOfWar.Abort();
        
        gauge.gameObject.SetActive(false);

        SetButtons(false);

        // 최종 점수 출력
        finalScore = score;
        finalScoreText.text = finalScore.ToString();
        resultPanel.SetActive(true);

        switch (reason)
        {
            case GameEndReason.OutOfBait:
                Debug.Log("미끼를 모두 소진했다냥!");
                break;
            case GameEndReason.OutOfHp:
                Debug.Log("체력이 모두 떨어졌다냥!");
                break;
            case GameEndReason.VoluntaryExit:
                Debug.Log("낚시를 종료하겠다냥!");
                break;
        }
    }

    // button 활성화/비활성화
    public void SetButtons(bool isActive)
    {
        pauseButton.gameObject.SetActive(isActive);
        startFishingButton.gameObject.SetActive(isActive);
        shopButton.gameObject.SetActive(isActive);
    }

    // 일반 먹이 획득
    public void AcquireBait()
    {
        hasPurchasedRareBait = true;
    }

    // 먹이 사용
    public void UseBait()
    {
        baitCount--;
        UpdateUI();
    }

    // 체력 증가
    public void Heal()
    {
        hp++;
        UpdateUI();
    }

    // 체력 감소
    public void LoseHp()
    {
        hp--;
        UpdateUI();
    }

    // 자발적 게임 종료
    public void QuitGame()
    {
        FinishFishing(GameEndReason.VoluntaryExit);
    }

    // 낚싯대 등급 업그레이드
    public void UpgradeFishingRod()
    {
        if (currentFishingRodGrade >= FishingRodGrade.Epic)
        {
            return;
        }

        SetFishingRod(currentFishingRodGrade + 1);
    }

    // 낚싯대 값 세팅
    public void SetFishingRod(FishingRodGrade newGrade)
    {
        currentFishingRodGrade = newGrade;

        // 낚싯대 sprite 교체
        int index = (int)currentFishingRodGrade;
        if(fishingRodRenderer != null && index < fishingRodSprites.Length)
        {
            fishingRodRenderer.sprite = fishingRodSprites[index];
        }

        // 낚싯대 등급별 능력치 세부 조정
    }

    public void ResetFishingRod()
    {
        SetFishingRod(FishingRodGrade.Normal);
    }

    public void EarnCoin(int coinCount)
    {
        this.coinCount += coinCount;
        UpdateUI();
    }

    public void spendCoin(int coinCount)
    {
        this.coinCount -= coinCount;
        UpdateUI();
    }

    // 점수 추가
    public void AddScore(int fishScore)
    {
        float scoreMultiplier = ((int)currentFishingRodGrade + 2) / 2f;
        float multipliedScore = fishScore * scoreMultiplier;

        score += (int)multipliedScore;
        UpdateUI();
    }

    // UI text 와 실제 변수 값 동기화
    public void UpdateUI()
    {
        baitCountText.text = baitCount.ToString();
        hpText.text = hp.ToString();
        coinCountText.text = coinCount.ToString();
        scoreText.text = score.ToString();
    }
}
