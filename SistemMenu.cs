using UnityEngine;
using UnityEngine.UI;

public class SistemMenu : MonoBehaviour
{
    [Header("--- PENGATURAN PAUSE ---")]
    public GameObject panelPause;

    [Header("--- PENGATURAN VOLUME ---")]
    public Slider sliderMusic;
    public Slider sliderSFX;
    public AudioSource suaraContohSFX;

    // Gembok rahasia agar suara tidak bocor di awal
    private bool gameSudahMulai = false; 

    void Start()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (sliderMusic != null)
        {
            sliderMusic.value = PlayerPrefs.GetFloat("SimpananMusic", 0.5f);
            AturVolumeMusic(sliderMusic.value);
            sliderMusic.onValueChanged.AddListener(AturVolumeMusic);
        }

        if (sliderSFX != null)
        {
            sliderSFX.value = PlayerPrefs.GetFloat("SimpananSFX", 0.5f);
            AturVolumeSFX(sliderSFX.value); 
            sliderSFX.onValueChanged.AddListener(AturVolumeSFX);
        }

        GameObject musikObj = GameObject.Find("MusicManager"); 
        if (musikObj != null)
        {
            AudioSource sumberMusik = musikObj.GetComponent<AudioSource>();
            if (sumberMusik != null) sumberMusik.ignoreListenerPause = true;
        }

        if (suaraContohSFX != null)
        {
            suaraContohSFX.ignoreListenerPause = true;
        }

        // Semua setting awal selesai, buka gemboknya!
        gameSudahMulai = true; 
    }

    public void JedaGame()
    {
        if (panelPause != null) panelPause.SetActive(true); 
        Time.timeScale = 0f;        
        AudioListener.pause = true; 
    }

    public void LanjutGame()
    {
        if (panelPause != null) panelPause.SetActive(false); 
        Time.timeScale = 1f;         
        AudioListener.pause = false; 
    }

    public void AturVolumeMusic(float nilai)
    {
        PlayerPrefs.SetFloat("SimpananMusic", nilai);
        GameObject musikObj = GameObject.Find("MusicManager"); 
        if (musikObj != null)
        {
            AudioSource sumberMusik = musikObj.GetComponent<AudioSource>();
            if (sumberMusik != null) sumberMusik.volume = nilai;
        }
    }

    public void AturVolumeSFX(float nilai)
    {
        PlayerPrefs.SetFloat("SimpananSFX", nilai);
        
        // --- INI DIA KODINGAN UNITY PALING MUTAKHIR ---
        // FindObjectsInactive.Include memastikan suara yang sedang mati pun ikut tersetting volumenya
        AudioSource[] semuaSuara = FindObjectsByType<AudioSource>(FindObjectsInactive.Include);
        
        foreach (AudioSource suara in semuaSuara)
        {
            if (suara.gameObject.name != "MusicManager")
            {
                suara.volume = nilai;
            }
        }

        if (gameSudahMulai == true && suaraContohSFX != null && !suaraContohSFX.isPlaying)
        {
            suaraContohSFX.Play();
        }
    }
}