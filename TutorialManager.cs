using UnityEngine;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
    public GameObject panelInstruksi;
    public Toggle checkJanganTampilLagi; 
    
    // --- TAMBAHAN BARU: Slot untuk memasukkan Scroll View ---
    public ScrollRect scrollRect; 

    void Start()
    {
        // Cek database internal game: Apakah tutorial harus muncul otomatis? (Default: 1 = ya)
        if (PlayerPrefs.GetInt("ShowTutorial", 1) == 1)
        {
            BukaTutorial(); // Membuka sekaligus memaksa scroll ke atas
        }
        else
        {
            panelInstruksi.SetActive(false);
        }
    }

    // Fungsi untuk membuka panel
    public void BukaTutorial()
    {
        panelInstruksi.SetActive(true);

        // --- TRICK PAMUNGKAS: Memaksa teks kembali ke paling atas ---
        if (scrollRect != null)
        {
            Canvas.ForceUpdateCanvases(); // Memaksa Unity menghitung ulang ukuran teks saat ini
            scrollRect.verticalNormalizedPosition = 1f; // 1f artinya mentok paling atas (Pendahuluan)
        }
    }

    // Fungsi untuk menutup panel
    public void TutupTutorial()
    {
        if (checkJanganTampilLagi != null && checkJanganTampilLagi.isOn)
        {
            PlayerPrefs.SetInt("ShowTutorial", 0); 
        }
        
        panelInstruksi.SetActive(false);
    }

    // Fungsi reset (jika diperlukan)
    public void ResetTutorial()
    {
        PlayerPrefs.SetInt("ShowTutorial", 1);
    }
}