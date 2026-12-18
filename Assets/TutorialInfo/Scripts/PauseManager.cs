using UnityEngine;

public class PauseManager : MonoBehaviour
{
    public static PauseManager instance;

    // 일시 정지 시, 다른 곳 터치를 막아주는 dim panel
    public GameObject PauseButton;
    public GameObject dimPanel2;

    public GameObject ContinueButton;
    public GameObject SettingsButton;
    public GameObject QuitButton;

    void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ClosePauseMenu();
    }

    // 일시정지 메뉴 open, OnClick 에 연결
    public void OpenPauseMenu()
    {
        SoundEffectManager.instance.PlayClick();
        dimPanel2.SetActive(true);

        ContinueButton.SetActive(true);
        SettingsButton.SetActive(true);
        QuitButton.SetActive(true);
    }

    // 일시정지 메뉴 close
    public void ClosePauseMenu()
    {
        ContinueButton.SetActive(false);
        SettingsButton.SetActive(false);
        QuitButton.SetActive(false);

        dimPanel2.SetActive(false);
    }

    public void Continue()
    {
        ClosePauseMenu();
    }

    public void Settings()
    {
        ClosePauseMenu();
        SettingsManager.instance.OpenSettings();
    }

    public void Quit()
    {
        GroupManager.instance.ShowLobby();
    }
}
