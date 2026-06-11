using UnityEngine;
using UnityEngine.SceneManagement;

public class BGMManager : MonoBehaviour
{
    public static BGMManager instance;

    [Header("Referensi Audio Source")]
    public AudioSource audioMainMenu; // Isi saat di scene Main Menu
    public AudioSource audioGameplay; // Isi saat di scene Gameplay
    public AudioSource audioWin;      // Isi saat di scene Gameplay

    void Awake()
    {
        if (instance == null) instance = this;
        // Tidak pakai DontDestroyOnLoad agar tidak bentrok dengan scene lain
    }

    void Start()
    {
        // --- TAMBAHAN BARU: Paksa matikan musik menang di awal agar tidak bocor ---
        if (audioWin != null) audioWin.Stop();

        // Otomatis membaca volume dari Slider Main Menu
        float volumeTersimpan = PlayerPrefs.GetFloat("SimpananMusic", 0.5f);
        UbahVolumeMusikGlobal(volumeTersimpan);

        // Cek sedang berada di scene mana untuk memutar musik yang pas
        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            MainkanMusikMainMenu();
        }
        else
        {
            MainkanMusikGameplay();
        }
    }

    public void UbahVolumeMusikGlobal(float volume)
    {
        if (audioMainMenu != null) audioMainMenu.volume = volume;
        if (audioGameplay != null) audioGameplay.volume = volume;
        if (audioWin != null) audioWin.volume = volume;
    }

    public void MainkanMusikMainMenu()
    {
        if (audioMainMenu != null && !audioMainMenu.isPlaying)
        {
            audioMainMenu.loop = true;
            audioMainMenu.Play();
        }
    }

    public void MainkanMusikGameplay()
    {
        if (audioGameplay != null && !audioGameplay.isPlaying)
        {
            audioGameplay.loop = true;
            audioGameplay.Play();
        }
    }

    public void StopBGMGameplay()
    {
        if (audioGameplay != null && audioGameplay.isPlaying)
        {
            audioGameplay.Stop();
        }
    }

    public void MainkanMusikMenang()
    {
        StopBGMGameplay();
        if (audioWin != null && !audioWin.isPlaying)
        {
            audioWin.loop = false;
            audioWin.Play();
        }
    }

    public void ResumeBGM() { if (audioGameplay != null) audioGameplay.UnPause(); }
    public void PauseBGM() { if (audioGameplay != null) audioGameplay.Pause(); }
}