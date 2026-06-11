using UnityEngine;

public class MainMenuKucelError : MonoBehaviour
{
    [Header("Pengaturan Pantulan (Ala DVD)")]
    public float kecepatan = 300f; // Seberapa cepat Kucel meluncur

    private RectTransform rectTransform;
    private RectTransform canvasRect;
    private Vector2 arahGerak;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        
        // Mencari Canvas utama untuk dijadikan batas pantulan
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            canvasRect = canvas.GetComponent<RectTransform>();
        }

        // Menentukan arah gerak awal secara acak (pasti diagonal)
        float arahX = Random.Range(0, 2) == 0 ? -1f : 1f;
        float arahY = Random.Range(0, 2) == 0 ? -1f : 1f;
        arahGerak = new Vector2(arahX, arahY).normalized;
    }

    void Update()
    {
        if (canvasRect == null) return;

        // 1. Kucel meluncur lurus sesuai arah
        rectTransform.anchoredPosition += arahGerak * kecepatan * Time.deltaTime;

        // 2. Menghitung jarak maksimal ke ujung layar (Ukuran Layar dibagi 2, dikurangi Ukuran Kucel dibagi 2)
        float batasX = (canvasRect.rect.width / 2f) - (rectTransform.rect.width / 2f);
        float batasY = (canvasRect.rect.height / 2f) - (rectTransform.rect.height / 2f);

        Vector2 posisiSekarang = rectTransform.anchoredPosition;

        // 3. Deteksi Tabrakan Sisi Kanan dan Kiri
        if (posisiSekarang.x >= batasX && arahGerak.x > 0)
        {
            arahGerak.x *= -1; // Memantul ke kiri
        }
        else if (posisiSekarang.x <= -batasX && arahGerak.x < 0)
        {
            arahGerak.x *= -1; // Memantul ke kanan
        }

        // 4. Deteksi Tabrakan Sisi Atas dan Bawah
        if (posisiSekarang.y >= batasY && arahGerak.y > 0)
        {
            arahGerak.y *= -1; // Memantul ke bawah
        }
        else if (posisiSekarang.y <= -batasY && arahGerak.y < 0)
        {
            arahGerak.y *= -1; // Memantul ke atas
        }
    }
}