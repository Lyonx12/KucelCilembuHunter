using UnityEngine;
using UnityEngine.UI;
using TMPro; 
using System.Collections;

public class ThemeManager : MonoBehaviour
{
    [Header("Masukkan Panel Tema Di Sini")]
    public GameObject temaTerang;
    public GameObject temaGelap;

    [Header("Efek Transisi (Fade)")]
    public CanvasGroup fadeScreen;
    public float kecepatanFade = 3f;

    [Header("Elemen UI (Wadah)")]
    public Image[] semuaTombol; 
    public TextMeshProUGUI[] teksDalamTombol; // Teks yang ada di dalam kotak tombol
    public TextMeshProUGUI[] teksJudulLuar;   // Teks yang ada di luar (Judul game, dll)

    [Header("Warna Mode Gelap (Kucel)")]
    public Color warnaTombolGelap = Color.white;
    public Color warnaTeksTombolGelap = Color.black; 
    public Color warnaTeksJudulGelap = Color.white; // Background gelap, judul harus putih

    [Header("Warna Mode Terang (Pico)")]
    public Color warnaTombolTerang = new Color(0.2f, 0.2f, 0.2f); // Abu-abu gelap / Hitam
    public Color warnaTeksTombolTerang = Color.white; 
    public Color warnaTeksJudulTerang = Color.black; // Background terang, judul harus hitam

    private bool isTemaGelap;
    private bool sedangTransisi = false;

    void Start()
    {
        isTemaGelap = PlayerPrefs.GetInt("TemaGelap_Save", 1) == 1;
        TerapkanTema();
        
        if (fadeScreen != null) 
        {
            fadeScreen.alpha = 0f;
            fadeScreen.blocksRaycasts = false;
        }
    }

    public void GantiTema()
    {
        if (sedangTransisi || fadeScreen == null) return; 
        StartCoroutine(TransisiFade());
    }

    IEnumerator TransisiFade()
    {
        sedangTransisi = true;
        fadeScreen.blocksRaycasts = true;

        while (fadeScreen.alpha < 1f)
        {
            fadeScreen.alpha += Time.deltaTime * kecepatanFade;
            yield return null;
        }

        isTemaGelap = !isTemaGelap;
        PlayerPrefs.SetInt("TemaGelap_Save", isTemaGelap ? 1 : 0);
        TerapkanTema();

        yield return new WaitForSeconds(0.2f);

        while (fadeScreen.alpha > 0f)
        {
            fadeScreen.alpha -= Time.deltaTime * kecepatanFade;
            yield return null;
        }

        fadeScreen.blocksRaycasts = false;
        sedangTransisi = false;
    }

    void TerapkanTema()
    {
        temaGelap.SetActive(isTemaGelap);
        temaTerang.SetActive(!isTemaGelap);

        // --- SISTEM WARNA PINTAR ---
        Color warnaTombolAktif = isTemaGelap ? warnaTombolGelap : warnaTombolTerang;
        Color warnaTeksTombolAktif = isTemaGelap ? warnaTeksTombolGelap : warnaTeksTombolTerang;
        Color warnaTeksJudulAktif = isTemaGelap ? warnaTeksJudulGelap : warnaTeksJudulTerang;

        // Mengecat background tombol
        foreach (Image tombol in semuaTombol)
        {
            if (tombol != null) tombol.color = warnaTombolAktif;
        }

        // Mengecat teks di dalam tombol
        foreach (TextMeshProUGUI teksTombol in teksDalamTombol)
        {
            if (teksTombol != null) teksTombol.color = warnaTeksTombolAktif;
        }

        // Mengecat teks judul di luar
        foreach (TextMeshProUGUI teksJudul in teksJudulLuar)
        {
            if (teksJudul != null) teksJudul.color = warnaTeksJudulAktif;
        }
    }

    // Fungsi khusus untuk menutup game sepenuhnya
    public void KeluarDariGame()
    {
        Debug.Log("Pemain menekan tombol keluar game...");
        
        // Perintah untuk menutup aplikasi/game
        Application.Quit(); 
    }
}