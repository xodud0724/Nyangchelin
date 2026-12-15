using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager instance;

    public GameObject settingPanel;

    public Slider soundVolumeSlider; // Inspector에서 Min: 0, Max: 1 설정
    public Slider syncSlider;        // Inspector에서 Min: -0.3, Max: 0.3 설정

    public float SoundVolume { get; private set; }
    public float SyncOffset { get; private set; }

    void Awake()
    {
        instance = this;

        // 저장된 값 불러오기 (없으면 기본값 1, 0)
        SoundVolume = PlayerPrefs.GetFloat("SoundVolume", 1f);
        SyncOffset = PlayerPrefs.GetFloat("SyncOffset", 0f);

        // 이벤트 연결 후 초기값 반영 (텍스트와 볼륨도 자동으로 갱신됨)
        soundVolumeSlider.onValueChanged.AddListener(OnSoundVolumeChanged);
        syncSlider.onValueChanged.AddListener(OnSyncOffsetChanged);

        soundVolumeSlider.value = SoundVolume;
        syncSlider.value = SyncOffset;

        OnSoundVolumeChanged(SoundVolume);
        OnSyncOffsetChanged(SyncOffset);

        settingPanel.SetActive(false);
    }

    public void OpenSettings()
    {
        settingPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        PlayerPrefs.SetFloat("SoundVolume", SoundVolume);
        PlayerPrefs.SetFloat("SyncOffset", SyncOffset);
        PlayerPrefs.Save();

        settingPanel.SetActive(false);
    }

    void OnSoundVolumeChanged(float value)
    {
        SoundVolume = value;
        AudioListener.volume = value;
    }

    void OnSyncOffsetChanged(float value)
    {
        SyncOffset = value;
    }
}