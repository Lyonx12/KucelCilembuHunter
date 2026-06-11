using UnityEngine;
using System.Collections;

public class UlarJebakan : MonoBehaviour
{
    [Header("Pengaturan Waktu & Kecepatan (Normal)")]
    [Tooltip("Berapa detik waktu tempuh dari Pico ke Kardus?")]
    public float waktuMenujuKardus = 5f; // Dipercepat dari 15 detik menjadi 5 detik
    
    [Tooltip("Berapa detik untuk 1 kali putaran penuh (360 derajat)?")]
    public float waktuSatuPutaran = 4f; // Dipercepat drastis dari 45 detik menjadi 4 detik!
    
    [Tooltip("Lebar lingkaran saat mengelilingi kardus")]
    public float radiusPutar = 2.8f; 

    public Transform targetKardus;
    private bool sudahSampai = false;
    private float sudut = 0f;
    private SpriteRenderer sr;
    private bool sedangMati = false;

    // Variabel Logika Ngesot
    private bool bisaGerak = false;
    private float speedJalanNgesot;
    private float speedPutarNgesot;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        // Kompensasi rasio waktu ngesot (0.25 detik gerak dari total 0.4 detik siklus = 62.5% waktu gerak)
        // Multiplier kecepatannya adalah 1.6 agar total waktunya tetap akurat.
        speedPutarNgesot = (360f / waktuSatuPutaran) * 1.6f;

        StartCoroutine(HitungKecepatanJalanAwal());
        StartCoroutine(AnimasiNgesotCepat());
    }

    IEnumerator HitungKecepatanJalanAwal()
    {
        yield return null; 
        
        if (targetKardus != null)
        {
            float jarakTotal = Vector3.Distance(transform.position, targetKardus.position);
            float jarakTempuh = Mathf.Max(0.1f, jarakTotal - radiusPutar);
            
            // Hitung kecepatan lari berdasarkan waktu yang baru
            speedJalanNgesot = (jarakTempuh / waktuMenujuKardus) * 1.6f; 
        }
    }

    void Update()
    {
        if (sedangMati) return;

        if (targetKardus == null || !targetKardus.gameObject.activeInHierarchy)
        {
            StartCoroutine(FadeOutDanHancur());
            return;
        }

        // --- SISTEM GERAK PUTUS-PUTUS (NGESOT) ---
        if (bisaGerak)
        {
            if (!sudahSampai)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetKardus.position, speedJalanNgesot * Time.deltaTime);
                
                if (Vector3.Distance(transform.position, targetKardus.position) <= radiusPutar)
                {
                    sudahSampai = true;
                    Vector3 arah = transform.position - targetKardus.position;
                    sudut = Mathf.Atan2(arah.y, arah.x) * Mathf.Rad2Deg;
                }
            }
            else
            {
                sudut += speedPutarNgesot * Time.deltaTime;
                float rad = sudut * Mathf.Deg2Rad;
                float x = targetKardus.position.x + Mathf.Cos(rad) * radiusPutar;
                float y = targetKardus.position.y + Mathf.Sin(rad) * radiusPutar;
                transform.position = new Vector3(x, y, transform.position.z);
            }
        }
    }

    // Trik Visual Ngesot yang Agresif dan Cepat
    IEnumerator AnimasiNgesotCepat()
    {
        while (!sedangMati)
        {
            // --- FASE 1: MENERKAM KE DEPAN (SANGAT CEPAT) ---
            bisaGerak = true; 
            
            // Badan ditarik lebih panjang agar terlihat melompat jauh
            transform.localScale = new Vector3(1.5f, 0.6f, 1f); 
            
            // Condong lebih tajam (-15 derajat)
            transform.localRotation = Quaternion.Euler(0, 0, -15f); 
            
            yield return new WaitForSeconds(0.25f); // Gerak maju hanya 0.25 detik (Snappy/Gesit)

            // --- FASE 2: MENARIK EKOR CEPAT (BERHENTI SEJENAK) ---
            bisaGerak = false; 
            
            // Badan kembali menebal
            transform.localScale = new Vector3(0.8f, 1.2f, 1f); 
            transform.localRotation = Quaternion.Euler(0, 0, 0f); 

            yield return new WaitForSeconds(0.15f); // Jeda istirahat sangat singkat (0.15 detik)
        }
    }

    // Animasi Hilang Perlahan
    IEnumerator FadeOutDanHancur()
    {
        sedangMati = true;
        if (sr != null)
        {
            Color warnaUlar = sr.color;
            while (warnaUlar.a > 0)
            {
                warnaUlar.a -= Time.deltaTime * 2f; 
                sr.color = warnaUlar;
                yield return null;
            }
        }
        Destroy(gameObject); 
    }

    // Jebakan mematung untuk Kucel
    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player") && !sedangMati)
        {
            KucelController kucel = col.GetComponent<KucelController>();
            if (kucel != null) 
            {
                kucel.StartCoroutine(kucel.KenaUlar());
            }
        }
    }
}