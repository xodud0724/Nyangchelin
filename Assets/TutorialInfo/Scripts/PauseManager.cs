using UnityEngine;

public class PauseManager : MonoBehaviour
{
    public static PauseManager instance;

    public GameObject PauseButton;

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
