using UnityEngine;

public class SoundEffectManager : MonoBehaviour
{
    public static SoundEffectManager instance;

    public AudioSource playSound; // 음성 파일 문제
    public AudioSource biteSound;
    public AudioSource noteSpawnSound;
    public AudioSource clickSound;
    public AudioSource footprintSound;
    public AudioSource yesSound;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlayStart()
    {
        playSound.PlayOneShot(playSound.clip);
    }

    public void PlayBite()
    {
        biteSound.PlayOneShot(biteSound.clip);
    }

    public void PlayNoteSpawn()
    {
        noteSpawnSound.PlayOneShot(noteSpawnSound.clip);
    }

    public void PlayClick()
    {
        clickSound.PlayOneShot(clickSound.clip);

    }

    public void PlayFootprint()
    {
        footprintSound.PlayOneShot(footprintSound.clip);
    }

    public void PlayYes()
    {
        yesSound.PlayOneShot(yesSound.clip);
    }
}