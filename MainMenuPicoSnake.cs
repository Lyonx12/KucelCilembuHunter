using System.Collections.Generic;
using UnityEngine;

public class MainMenuPicoSnake : MonoBehaviour
{
    [Header("Pengaturan Gerak Ular")]
    public float kecepatan = 350f;
    public float jarakTurun = 150f;

    [Header("Pengaturan Makanan (Apel/Ubi)")]
    public GameObject prefabApel;   
    public float jarakAntarApel = 120f; 
    public float radiusMakan = 60f; 

    private RectTransform rectTransform;
    private RectTransform canvasRect;
    private int arahX = 1; 
    
    private List<GameObject> daftarApel = new List<GameObject>();

    // Variabel untuk menyimpan titik kordinat agar SIMETRIS 100%
    private float gridStartX;
    private float gridBatasX;
    private float gridStartY;
    private float gridBatasY;
    private int jmlKolom;
    private int jmlBaris;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas != null) canvasRect = canvas.GetComponent<RectTransform>();

        HitungBatasSimetris(); // 1. Hitung dulu ukurannya!
        BuatKebunApel();       // 2. Tanam ubinya!
        MulaiDariAwal();       // 3. Pico mulai makan!
    }

    void Update()
    {
        if (canvasRect == null) return;

        Vector2 posisi = rectTransform.anchoredPosition;

        // Pico meluncur lurus
        posisi.x += arahX * kecepatan * Time.deltaTime;

        // Deteksi tabrak batas ujung Ubi Kanan (Bukan layar lagi, tapi ubi terakhir)
        if (posisi.x >= gridBatasX && arahX > 0)
        {
            arahX = -1;
            posisi.x = gridBatasX;
            posisi.y -= jarakTurun;
            BalikBadan();
        }
        // Deteksi tabrak batas ujung Ubi Kiri
        else if (posisi.x <= gridStartX && arahX < 0)
        {
            arahX = 1;
            posisi.x = gridStartX;
            posisi.y -= jarakTurun;
            BalikBadan();
        }

        // --- CEK MAKAN UBI ---
        MakanApel();

        // Kalau turun ngelewatin baris ubi paling bawah, ulang dari atas!
        if (posisi.y < gridBatasY)
        {
            MulaiDariAwal();
        }

        rectTransform.anchoredPosition = posisi;
    }

    void HitungBatasSimetris()
    {
        if (canvasRect == null) return;

        // Hitung area layar yang bisa dipakai
        float areaLebar = canvasRect.rect.width - rectTransform.rect.width;
        float areaTinggi = canvasRect.rect.height - rectTransform.rect.height;

        // Tentukan jumlah kolom dan baris yang muat
        jmlKolom = Mathf.FloorToInt(areaLebar / jarakAntarApel) + 1;
        jmlBaris = Mathf.FloorToInt(areaTinggi / jarakTurun) + 1;

        // Hitung TOTAL ukuran blok kebun secara utuh
        float totalLebarKebun = (jmlKolom - 1) * jarakAntarApel;
        float totalTinggiKebun = (jmlBaris - 1) * jarakTurun;

        // Tentukan titik mulainya dengan membagi 2 sisa jarak (agar berada tepat di TENGAH)
        gridStartX = -totalLebarKebun / 2f;
        gridBatasX = totalLebarKebun / 2f;
        
        gridStartY = totalTinggiKebun / 2f;
        gridBatasY = -totalTinggiKebun / 2f;
    }

    void BuatKebunApel()
    {
        if (prefabApel == null) return;

        // Menyusun ubi dengan matematika angka pasti (anti-error)
        for (int baris = 0; baris < jmlBaris; baris++)
        {
            for (int kolom = 0; kolom < jmlKolom; kolom++)
            {
                float posX = gridStartX + (kolom * jarakAntarApel);
                float posY = gridStartY - (baris * jarakTurun);

                GameObject apelBaru = Instantiate(prefabApel, transform.parent);
                RectTransform apelRect = apelBaru.GetComponent<RectTransform>();
                apelRect.anchoredPosition = new Vector2(posX, posY);
                
                apelBaru.transform.SetAsFirstSibling();
                daftarApel.Add(apelBaru);
            }
        }
        
        prefabApel.SetActive(false); // Matikan cetakan aslinya
    }

    void MakanApel()
    {
        foreach (GameObject apel in daftarApel)
        {
            if (apel.activeSelf) 
            {
                float jarak = Vector2.Distance(rectTransform.anchoredPosition, apel.GetComponent<RectTransform>().anchoredPosition);
                
                if (jarak < radiusMakan)
                {
                    apel.SetActive(false); 
                }
            }
        }
    }

    void BalikBadan()
    {
        Vector3 skala = rectTransform.localScale;
        skala.x = Mathf.Abs(skala.x) * arahX; // Pastikan skala ter-kali dengan benar
        rectTransform.localScale = skala;
    }

    void MulaiDariAwal()
    {
        // Taruh Pico persis di koordinat Ubi pojok Kiri Atas
        rectTransform.anchoredPosition = new Vector2(gridStartX, gridStartY);
        arahX = 1;
        BalikBadan();

        foreach (GameObject apel in daftarApel)
        {
            apel.SetActive(true);
        }
    }
}