using UnityEngine;

public class EfekAirKolam : MonoBehaviour
{
    [Header("Pengaturan Gelombang Air")]
    public float kecepatanOmbak = 2f;    // Seberapa cepat air bergoyang
    public float kekuatanScale = 0.02f;  // Seberapa besar air memuai (jangan terlalu besar)
    public float kekuatanGerak = 0.05f;  // Seberapa jauh goyangan air ke kiri/kanan

    private Vector3 ukuranAwal;
    private Vector3 posisiAwal;

    void Start()
    {
        // Menyimpan ukuran dan posisi asli kolam saat game baru mulai
        ukuranAwal = transform.localScale;
        posisiAwal = transform.localPosition;
    }

    void Update()
    {
        // 1. EFEK MEMUAI (Squash & Stretch)
        // Menggunakan Cos dan Sin agar saat melebar, dia menyusut di arah berlawanan (seperti air beneran)
        float gelombangX = Mathf.Sin(Time.time * kecepatanOmbak) * kekuatanScale;
        float gelombangY = Mathf.Cos(Time.time * kecepatanOmbak) * kekuatanScale;

        transform.localScale = new Vector3(ukuranAwal.x + gelombangX, ukuranAwal.y + gelombangY, ukuranAwal.z);

        // 2. EFEK BERGOYANG
        // Menggeser kolam sedikit ke kiri dan kanan dengan mulus
        float goyangX = Mathf.Sin(Time.time * kecepatanOmbak * 0.7f) * kekuatanGerak;
        transform.localPosition = new Vector3(posisiAwal.x + goyangX, posisiAwal.y, posisiAwal.z);
    }
}