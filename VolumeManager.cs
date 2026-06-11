using UnityEngine;
using UnityEngine.UI;

public class VolumeManager : MonoBehaviour
{
    [Header("Slider UI")]
    public Slider sliderMusic;
    public Slider sliderSFX;

    [Header("Preview Audio (Akan bunyi saat Slider SFX digeser)")]
    public AudioSource sumberSuaraTest; 
    public AudioClip suaraTest;         

    void Start()
    {
        // --- 1. SETUP SLIDER MUSIC ---
        if (sliderMusic != null)
        {
            float simpananMusic = PlayerPrefs.GetFloat("SimpananMusic", 0.5f);
            
            // Set nilai slider TANPA memicu event bunyi (Diam-diam)
            sliderMusic.SetValueWithoutNotify(simpananMusic); 
            AturVolumeMusic(simpananMusic); // Terapkan volume ke lagu
            
            // Pasang pendengar: Baru bekerja kalau pemain menggeser manual
            sliderMusic.onValueChanged.AddListener(AturVolumeMusic);
        }

        // --- 2. SETUP SLIDER SFX ---
        if (sliderSFX != null)
        {
            float simpananSFX = PlayerPrefs.GetFloat("SimpananSFX", 0.5f);
            
            // Set nilai slider TANPA memicu efek suara testing (Diam-diam)
            sliderSFX.SetValueWithoutNotify(simpananSFX); 
            TerapkanVolumeSFXDiamDiam(simpananSFX); // Terapkan volume ke efek game
            
            // Pasang pendengar: Baru akan memutar suara kalau pemain menggeser manual
            sliderSFX.onValueChanged.AddListener(GeserSliderSFX);
        }
    }

    // Fungsi khusus merubah Musik (Background terus berjalan tanpa reset)
    public void AturVolumeMusic(float nilai)
    {
        PlayerPrefs.SetFloat("SimpananMusic", nilai);
        if (BGMManager.instance != null) 
        {
            BGMManager.instance.UbahVolumeMusikGlobal(nilai);
        }
    }

    // Fungsi khusus mengubah volume SFX tanpa memutar suara (Untuk inisialisasi awal)
    private void TerapkanVolumeSFXDiamDiam(float nilai)
    {
        PlayerPrefs.SetFloat("SimpananSFX", nilai);
        
        AudioSource[] semuaSuara = FindObjectsByType<AudioSource>(FindObjectsInactive.Exclude);
        foreach (AudioSource suara in semuaSuara)
        {
            // Jangan ubah volume MusicManager
            if (suara.gameObject.name != "MusicManager")
            {
                suara.volume = nilai;
            }
        }
    }

    // Fungsi yang dipanggil HANYA saat pemain menggeser Slider SFX
    public void GeserSliderSFX(float nilai)
    {
        TerapkanVolumeSFXDiamDiam(nilai); // Ubah volumenya

        // Putar efek suaranya sebagai preview
        if (sumberSuaraTest != null && suaraTest != null)
        {
            sumberSuaraTest.volume = nilai;
            
            // Pengecekan !isPlaying agar tidak berisik seperti senapan mesin saat digeser cepat
            if (!sumberSuaraTest.isPlaying) 
            {
                sumberSuaraTest.PlayOneShot(suaraTest);
            }
        }
    }
}