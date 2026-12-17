using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager instance;

    // 설정 보여주는 settings panel, 다른 곳 터치를 막아주는 dim panel
    public GameObject settingPanel;
    
    // 사운드 조절, 싱크 조절
    public Slider soundVolumeSlider;
    public Slider syncSlider;
    public TMP_Text volumeText;
    public TMP_Text offsetText;

    // PlayerPrefs 키 (정수 단계 저장, 예전 float 키와 겹치지 않게 이름을 다르게 함)
    private const string SoundLevelKey = "SoundLevel";
    private const string SyncLevelKey = "SyncLevel";

    private const int SoundMaxLevel = 10;      // 소리 단계 0 ~ 10, 한 칸 = 볼륨 10%
    private const int SoundDefaultLevel = 5;   // 처음 실행할 때의 소리 단계
    private const int SyncMaxLevel = 5;        // 싱크 단계 -5 ~ 5
    private const float SyncStepSeconds = 0.02f; // 싱크 한 칸 = 20ms

    private int soundLevel;
    private int syncLevel;

    public float SoundVolume { get; private set; } // 0 ~ 1
    public float SyncOffset { get; private set; }  // 초, 양수면 효과음이 더 일찍 재생 (NoteSpawner 에서 사용)

    void Awake()
    {
        instance = this;

        // 저장된 단계 불러오기 (없으면 소리 5, 싱크 0)
        soundLevel = Mathf.Clamp(PlayerPrefs.GetInt(SoundLevelKey, SoundDefaultLevel), 0, SoundMaxLevel);
        syncLevel = Mathf.Clamp(PlayerPrefs.GetInt(SyncLevelKey, 0), -SyncMaxLevel, SyncMaxLevel);

        // 슬라이더 범위는 인스펙터 값과 상관없이 코드에서 정수 단계로 고정
        soundVolumeSlider.wholeNumbers = true;
        soundVolumeSlider.minValue = 0;
        soundVolumeSlider.maxValue = SoundMaxLevel;

        syncSlider.wholeNumbers = true;
        syncSlider.minValue = -SyncMaxLevel;
        syncSlider.maxValue = SyncMaxLevel;

        // 이벤트 연결 후 초기값 반영 (텍스트와 볼륨도 자동으로 갱신됨)
        soundVolumeSlider.onValueChanged.AddListener(OnSoundVolumeChanged);
        syncSlider.onValueChanged.AddListener(OnSyncOffsetChanged);

        soundVolumeSlider.value = soundLevel;
        syncSlider.value = syncLevel;

        // 저장값이 슬라이더 기본값과 같으면 onValueChanged 가 호출되지 않으므로 직접 반영
        OnSoundVolumeChanged(soundLevel);
        OnSyncOffsetChanged(syncLevel);

        settingPanel.SetActive(false);
    }

    public void OpenSettings()
    {
        settingPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        PlayerPrefs.SetInt(SoundLevelKey, soundLevel);
        PlayerPrefs.SetInt(SyncLevelKey, syncLevel);
        PlayerPrefs.Save();

        settingPanel.SetActive(false);
    }

    void OnSoundVolumeChanged(float value)
    {
        soundLevel = Mathf.RoundToInt(value);

        SoundVolume = soundLevel / (float)SoundMaxLevel;
        AudioListener.volume = SoundVolume;

        volumeText.text = soundLevel.ToString();
    }

    void OnSyncOffsetChanged(float value)
    {
        syncLevel = Mathf.RoundToInt(value);

        SyncOffset = syncLevel * SyncStepSeconds;

        offsetText.text = syncLevel > 0 ? $"+{syncLevel}" : syncLevel.ToString();
    }
}
