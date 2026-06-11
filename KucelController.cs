using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.Video;
using UnityEngine.InputSystem;
using System.IO; // Ditambahkan untuk manipulasi Path URL

public class KucelController : MonoBehaviour
{
    public static bool ucelSudahGerak = false;

    private PlayerControls controls;

    [Header("Pergerakan Kucel")]
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private float kecepatanSaatIni;

    [Header("Animasi Sprite Jalan Kucel")]
    public Sprite[] SpritesJalan;
    public float durasiPerFrameJalan = 0.15f;
    private int frameJalanSekarang;
    private float timerAnimasiJalan;

    [Header("Batas Pagar Map (Anti-Bawa Kabur)")]
    public bool gunakanBatasMap = true;
    public float minX = -11f;
    public float maxX = 11f;
    public float minY = -6f;
    public float maxY = 6f;

    [Header("Animasi Goyang Jalan")]
    public float kecepatanGoyang = 15f;
    public float sudutGoyang = 12f;

    [Header("Skill & Jumpscare")]
    public float scareRadius = 5f;

    [Header("Status Stealth (Ubi & Kardus)")]
    public bool sedangStealth = false;
    public bool sudahMakanUbi = false;
    public Color warnaTransparan = new Color(1f, 1f, 1f, 0.5f);
    public Color warnaNormal = Color.white;

    [Header("Ekspresi Kucel (Aset Gambar)")]
    public SpriteRenderer sr;
    public Sprite spriteNormal;
    public Sprite spriteMakan;
    public Sprite spriteSembunyi;
    public Sprite spriteKaget;
    public Sprite spriteWin;
    public Sprite spriteTerjebak;

    [Header("Web GL Streaming Assets (Wajib Isi Nama File .mp4/.webm)")]
    public string namaVideoMemeStealth = "meme_stealth.mp4";
    public string namaVideoBom = "bom_efek.mp4";
    public string namaVideoPanik = "kucel_panik.mp4";

    [Header("Efek Meme Video (Wujud Stealth)")]
    public GameObject objekVideoMeme;
    public VideoPlayer pemutarVideoMeme;

    [Header("Efek Meme Video (Bom / Kaget)")]
    public GameObject objekVideoBom;
    public VideoPlayer pemutarVideoBom;

    [Header("Video Kucel Takut")]
    public GameObject objekVideoTakut;
    private VideoPlayer pemutarVideoTakut;

    [Header("Mekanik Lompat Bebas")]
    public float gayaLompat = 6f;
    public float durasiLompat = 0.5f;
    public bool isJumping = false;
    private bool isGrounded = true;

    [Header("Mekanik Kardus")]
    public Transform objekKardus;
    public float kecepatanJalanKardus = 2f;
    public bool sedangDiKardus = false;

    [Header("UI Panel (Menang / Kalah)")]
    public GameObject winPanel;
    public GameObject losePanel;
    public GameObject tombolMainLagi;
    public GameObject tombolKeluar;
    public GameObject tombolMainLagiWin;
    public GameObject tombolKeluarWin;
    public TextMeshProUGUI teksMenang;
    private bool isGameOver = false;

    [Header("Efek Jumpscare Pop Cat")]
    public Image backgroundLose;
    public TextMeshProUGUI teksKalah;
    public RectTransform rectPopCat;
    public float durasiZoom = 0.4f;
    public float durasiFadeHitam = 2f;
    public float skalaMaksimal = 3f;

    [Header("Audio")]
    public AudioSource audioKucel;
    public AudioClip clipJalan;
    public bool isWalking = false;

    private SpawnerUbi spawnerCache;
    private RivalCatFSM[] semuaPicoCache;

    [HideInInspector] public bool sedangMakan = false;
    [HideInInspector] public bool sedangKenaKentut = false;

    private GameObject kardusTempatSembunyi;
    public bool isTerjebak = false;
    private int hitungJumpJebakan = 0;
    private bool isKebalJebakan = false;
    private bool isKebalJumpscare = false;
    private float kecepatanNormal;
    public bool sedangDiKolam = false;
    private float poolEntryTime;
    private float baseY;

    [SerializeField] private float bobbingAmplitude = 0.08f;
    [SerializeField] private float bobbingFrequency = 2f;
    [SerializeField] private float rotationAngle = 4f;

    void Awake()
    {
        ucelSudahGerak = false;
        SiapkanJoystick();
    }

    void OnEnable()
    {
        SiapkanJoystick();
        controls.Player.Enable();
    }

    void OnDisable()
    {
        if (controls != null) controls.Player.Disable();
    }

    void SiapkanJoystick()
    {
        if (controls == null)
        {
            controls = new PlayerControls();
            controls.Player.Jump.performed += ctx => TombolJump();
        }
    }

    void Start()
    {
        kecepatanNormal = moveSpeed;
        ucelSudahGerak = false;
        Time.timeScale = 1f;

        rb = GetComponent<Rigidbody2D>();
        if (sr == null) sr = GetComponent<SpriteRenderer>();

        if (sr != null)
        {
            sr.sprite = spriteNormal;
            sr.color = warnaNormal;
        }

        kecepatanSaatIni = moveSpeed;

        // --- Inisialisasi Aman WebGL untuk Video ---
        SiapkanVideoWebGL(pemutarVideoMeme, namaVideoMemeStealth, objekVideoMeme);
        SiapkanVideoWebGL(pemutarVideoBom, namaVideoBom, objekVideoBom);
        
        if (objekVideoTakut != null)
        {
            pemutarVideoTakut = objekVideoTakut.GetComponent<VideoPlayer>();
            SiapkanVideoWebGL(pemutarVideoTakut, namaVideoPanik, objekVideoTakut);
        }

        spawnerCache = Object.FindAnyObjectByType<SpawnerUbi>();
        semuaPicoCache = Object.FindObjectsByType<RivalCatFSM>(FindObjectsInactive.Include);
    }

    // Fungsi Pengaman Utama untuk WebGL Video Streaming
    private void SiapkanVideoWebGL(VideoPlayer vp, string namaFile, GameObject kontainer)
    {
        if (vp != null)
        {
            vp.source = VideoSource.Url;
            vp.url = Path.Combine(Application.streamingAssetsPath, namaFile);
            vp.playOnAwake = false;
            vp.audioOutputMode = VideoAudioOutputMode.None; // Paksa matikan suara agar lolos Autoplay Browser
            vp.Stop();
        }
        
        if (kontainer != null)
        {
            MeshRenderer mr = kontainer.GetComponent<MeshRenderer>();
            if (mr != null) mr.enabled = false;
            kontainer.SetActive(false); // Sembunyikan total untuk menghemat RAM
        }
    }

    void Update()
    {
        if (isGameOver)
        {
            transform.rotation = Quaternion.identity;
            return;
        }

        if (sedangMakan) return;

        Vector2 inputMentah = controls.Player.Move.ReadValue<Vector2>();
        bool playerPencetTombol = inputMentah.sqrMagnitude > 0.001f;

        if (isTerjebak)
        {
            moveInput = Vector2.zero;
            isWalking = false;
            playerPencetTombol = false;
        }
        else
        {
            moveInput = inputMentah;
            isWalking = playerPencetTombol;
        }

        if (isWalking && !ucelSudahGerak) ucelSudahGerak = true;

        if (playerPencetTombol && !isJumping)
        {
            if (inputMentah.x > 0) transform.localScale = new Vector3(1, 1, 1);
            else if (inputMentah.x < 0) transform.localScale = new Vector3(-1, 1, 1);

            float goyangAktif = sedangDiKardus ? (sudutGoyang * 0.3f) : sudutGoyang;
            float speedAktif = kecepatanGoyang;

            if (isTerjebak) speedAktif = kecepatanGoyang * 1.5f;
            else if (sedangDiKardus) speedAktif = kecepatanGoyang * 0.5f;

            float angle = Mathf.Sin(Time.time * speedAktif) * goyangAktif;
            if (inputMentah.x > 0) angle -= 5f;
            else if (inputMentah.x < 0) angle += 5f;

            transform.rotation = Quaternion.Euler(0, 0, angle);

            if (SpritesJalan != null && SpritesJalan.Length > 0 && !sedangDiKardus && !sudahMakanUbi && !isTerjebak)
            {
                timerAnimasiJalan += Time.deltaTime;
                if (timerAnimasiJalan >= durasiPerFrameJalan)
                {
                    timerAnimasiJalan = 0f;
                    frameJalanSekarang = (frameJalanSekarang + 1) % SpritesJalan.Length;
                    if (sr != null) sr.sprite = SpritesJalan[frameJalanSekarang];
                }
            }
        }
        else if (!isJumping)
        {
            transform.rotation = Quaternion.identity;
            if (!sedangDiKardus && !isGameOver && !isTerjebak && sr != null && sr.sprite != spriteKaget)
            {
                sr.sprite = spriteNormal;
            }
        }

        if (sedangDiKardus && kardusTempatSembunyi != null)
            kardusTempatSembunyi.transform.rotation = Quaternion.identity;

        if (isWalking && !isJumping && !sedangDiKardus && !sudahMakanUbi && !sedangStealth)
        {
            if (audioKucel != null && !audioKucel.isPlaying)
            {
                audioKucel.clip = clipJalan;
                audioKucel.Play();
            }
        }
        else
        {
            if (audioKucel != null && audioKucel.isPlaying) audioKucel.Stop();
        }

        if (sedangDiKolam)
        {
            float elapsed = Time.time - poolEntryTime;
            float angle = Mathf.Sin(elapsed * bobbingFrequency) * rotationAngle;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        UpdateVisuals();
    }

    void FixedUpdate()
    {
        if (isGameOver || isTerjebak) return;

        Vector2 targetPosition = rb.position + moveInput * kecepatanSaatIni * Time.fixedDeltaTime;

        if (sedangDiKolam)
        {
            float bob = Mathf.Sin(Time.time * bobbingFrequency) * bobbingAmplitude;
            targetPosition.y += bob * Time.fixedDeltaTime;
        }

        rb.MovePosition(targetPosition);

        if (gunakanBatasMap)
        {
            float batasX = Mathf.Clamp(transform.position.x, minX, maxX);
            float batasY = Mathf.Clamp(transform.position.y, minY, maxY);
            transform.position = new Vector3(batasX, batasY, transform.position.z);
        }
    }

    public void TombolJump()
    {
        if (isTerjebak) HitungJumpJebakanFungsi();
        else if (sedangDiKardus) KeluarKardusDanKagetin();
        else if (isGrounded && !isGameOver) StartCoroutine(ProsesLompatVisual());
    }

    void HitungJumpJebakanFungsi()
    {
        hitungJumpJebakan++;
        if (hitungJumpJebakan >= 2)
        {
            isTerjebak = false;
            hitungJumpJebakan = 0;
            isKebalJebakan = false;
            if (sr != null && spriteNormal != null) sr.sprite = spriteNormal;
        }
    }

    public void TombolSembunyiMelas()
    {
        if (!sedangDiKardus) CobaMasukKardus();
    }

    IEnumerator ProsesLompatVisual()
    {
        isJumping = true;
        isGrounded = false;

        Vector3 posisiAwalVideo = (objekVideoMeme != null) ? objekVideoMeme.transform.localPosition : Vector3.zero;

        float waktuBerjalan = 0f;
        float tinggiSebelumnya = 0f;

        while (waktuBerjalan < durasiLompat)
        {
            waktuBerjalan += Time.deltaTime;
            float progress = waktuBerjalan / durasiLompat;

            float tinggiSekarang = Mathf.Sin(progress * Mathf.PI) * gayaLompat * 0.3f;
            float selisihTinggi = tinggiSekarang - tinggiSebelumnya;
            tinggiSebelumnya = tinggiSekarang;

            transform.position = new Vector3(transform.position.x, transform.position.y + selisihTinggi, transform.position.z);

            if (objekVideoMeme != null && objekVideoMeme.activeSelf)
                objekVideoMeme.transform.localPosition = posisiAwalVideo + new Vector3(0, tinggiSekarang, 0);

            yield return null;
        }

        if (objekVideoMeme != null) objekVideoMeme.transform.localPosition = posisiAwalVideo;
        transform.rotation = Quaternion.identity;

        isJumping = false;
        isGrounded = true;
    }

    void CobaMasukKardus()
    {
        if (isGameOver || sedangDiKardus || !sudahMakanUbi) return;

        GameObject targetKardus = null;

        if (kardusTempatSembunyi != null) targetKardus = kardusTempatSembunyi;
        else if (objekKardus != null && Vector2.Distance(transform.position, objekKardus.position) < 3f)
        {
            targetKardus = objekKardus.gameObject;
        }

        if (targetKardus != null)
        {
            sedangDiKardus = true;
            sedangStealth = true;

            MatikanVideo(pemutarVideoMeme, objekVideoMeme);

            if (sr != null)
            {
                sr.enabled = true;
                sr.sprite = spriteSembunyi;
                sr.color = warnaNormal;
            }

            kecepatanSaatIni = kecepatanJalanKardus;
            kardusTempatSembunyi = targetKardus;
            kardusTempatSembunyi.SetActive(false);
        }
    }

    void KeluarKardusDanKagetin()
    {
        isKebalJumpscare = true;
        Invoke(nameof(MatikanKebalJumpscare), 2f);

        isKebalJebakan = true;
        StartCoroutine(AktifkanKebalJebakan(0.35f));

        ucelSudahGerak = false;
        sedangDiKardus = false;
        isTerjebak = false;
        sedangStealth = false;
        sudahMakanUbi = false;

        if (kardusTempatSembunyi != null)
        {
            Vector3 posisiCopot = transform.position;
            posisiCopot.z = kardusTempatSembunyi.transform.position.z;
            kardusTempatSembunyi.transform.position = posisiCopot;
            kardusTempatSembunyi.transform.rotation = Quaternion.identity;
            kardusTempatSembunyi.SetActive(true);
            kardusTempatSembunyi = null;
        }

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = true;

        kecepatanSaatIni = moveSpeed;
        MatikanVideo(pemutarVideoMeme, objekVideoMeme);

        if (semuaPicoCache != null)
        {
            foreach (RivalCatFSM pico in semuaPicoCache)
            {
                if (pico != null && Vector2.Distance(transform.position, pico.transform.position) <= scareRadius)
                {
                    pico.KenaJumpscare();
                }
            }
        }

        Invoke(nameof(KembaliMukaNormal), 1f);

        StartCoroutine(ProsesLompatVisual());
        StartCoroutine(JedaSpawnUbiAman());

        if (sr != null)
        {
            sr.sprite = spriteKaget;
            sr.color = warnaNormal;
        }
    }

    void MatikanKebalJumpscare() => isKebalJumpscare = false;

    IEnumerator AktifkanKebalJebakan(float detik)
    {
        yield return new WaitForSeconds(detik);
        isKebalJebakan = false;
    }

    public void TertangkapPico()
    {
        if (isGameOver || isKebalJumpscare) return;

        isGameOver = true;
        MatikanVideo(pemutarVideoMeme, objekVideoMeme);

        if (sr != null)
        {
            sr.enabled = true;
            sr.sprite = spriteKaget;
            sr.color = warnaNormal;
        }

        if (audioKucel != null) audioKucel.Stop();
        if (BGMManager.instance != null) BGMManager.instance.StopBGMGameplay();

        rb.linearVelocity = Vector2.zero;
        moveInput = Vector2.zero;

        CancelInvoke();
        StartCoroutine(EfekJumpscareMulus());
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (isGameOver) return;

        if (col.CompareTag("Ubi"))
        {
            if (sudahMakanUbi) return;
            StartCoroutine(ProsesMakanUbiJeda());
            Destroy(col.gameObject);
        }
        else if (col.CompareTag("Portal"))
        {
            MenangDong();
        }
        else if (col.CompareTag("Jebakan"))
        {
            if (!isKebalJebakan && !isJumping)
            {
                StartCoroutine(KenaJebakanKresek(col.gameObject));
            }
        }
        else if (col.CompareTag("Kardus") && !sedangDiKardus)
        {
            kardusTempatSembunyi = col.gameObject;
        }
    }

    IEnumerator ProsesMakanUbiJeda()
    {
        sedangMakan = true;
        if (rb != null) rb.linearVelocity = Vector2.zero;
        if (audioKucel != null) audioKucel.Stop();

        if (sr != null && spriteMakan != null)
        {
            sr.sprite = spriteMakan;
            sr.color = warnaNormal;
            sr.enabled = true;
        }

        MatikanVideo(pemutarVideoMeme, objekVideoMeme);
        yield return new WaitForSeconds(0.5f);

        sedangMakan = false;
        sedangStealth = true;
        sudahMakanUbi = true;

        if (sr != null) sr.enabled = false;
        PutarVideoAman(pemutarVideoMeme, objekVideoMeme);
    }

    void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag("Kardus") && !sedangDiKardus)
            kardusTempatSembunyi = null;
    }

    IEnumerator KenaJebakanKresek(GameObject kresek)
    {
        isKebalJebakan = true;

        if (sedangDiKardus && kardusTempatSembunyi != null)
        {
            Vector3 posisiCopotKardus = transform.position;
            posisiCopotKardus.z = kardusTempatSembunyi.transform.position.z;
            kardusTempatSembunyi.transform.position = posisiCopotKardus;
            kardusTempatSembunyi.transform.rotation = Quaternion.identity;
            kardusTempatSembunyi.SetActive(true);
            kardusTempatSembunyi = null;
        }

        sedangDiKardus = false;
        sedangStealth = false;
        sudahMakanUbi = false;

        kecepatanSaatIni = 0f;
        moveInput = Vector2.zero;
        isWalking = false;

        MatikanVideo(pemutarVideoMeme, objekVideoMeme);

        if (sr != null && spriteTerjebak != null) sr.sprite = spriteTerjebak;
        if (sr != null) sr.color = warnaNormal;
        if (kresek != null) kresek.SetActive(false);

        isTerjebak = true;
        hitungJumpJebakan = 0;

        while (isTerjebak) yield return null;
        if (isGameOver) yield break;

        if (kresek != null)
        {
            kresek.transform.position = transform.position;
            kresek.SetActive(true);

            Collider2D colKresek = kresek.GetComponent<Collider2D>();
            if (colKresek != null) colKresek.enabled = false;

            Rigidbody2D rbKresek = kresek.GetComponent<Rigidbody2D>();
            if (rbKresek != null)
            {
                rbKresek.bodyType = RigidbodyType2D.Dynamic;
                rbKresek.linearVelocity = Vector2.zero;
                rbKresek.AddForce(new Vector2(-3f, 5f), ForceMode2D.Impulse);
                rbKresek.AddTorque(10f);
            }

            if (colKresek != null) StartCoroutine(AktifkanColliderKresek(colKresek, 1.25f));
        }

        kecepatanSaatIni = moveSpeed;
        if (sr != null && spriteNormal != null) sr.sprite = spriteNormal;

        StartCoroutine(ProsesLompatVisual());
        StartCoroutine(JedaSpawnUbiAman());

        yield return new WaitForSeconds(durasiLompat + 0.2f);
        isKebalJebakan = false;
    }

    IEnumerator AktifkanColliderKresek(Collider2D col, float detik)
    {
        yield return new WaitForSeconds(detik);
        if (col != null) col.enabled = true;
    }

    IEnumerator EfekJumpscareMulus()
    {
        if (losePanel != null) losePanel.SetActive(true);
        if (tombolMainLagi != null) tombolMainLagi.SetActive(false);
        if (tombolKeluar != null) tombolKeluar.SetActive(false);
        if (teksKalah != null) teksKalah.text = "yahh ketangkep";

        float waktu = 0f;
        Color32 warnaAwal = new Color32(0, 0, 0, 0);
        Color32 warnaAkhir = new Color32(0, 0, 0, 255);
        Color warnaTeksAwal = new Color(1, 1, 1, 0);
        Color warnaTeksAkhir = new Color(1, 1, 1, 1);

        if (rectPopCat != null) rectPopCat.localScale = Vector3.zero;
        if (teksKalah != null) teksKalah.color = warnaTeksAwal;

        float waktuMaksimal = Mathf.Max(durasiZoom, durasiFadeHitam);

        while (waktu < waktuMaksimal)
        {
            waktu += Time.unscaledDeltaTime;
            float persenFade = Mathf.Clamp01(waktu / durasiFadeHitam);
            if (backgroundLose != null) backgroundLose.color = Color32.Lerp(warnaAwal, warnaAkhir, persenFade);
            if (teksKalah != null) teksKalah.color = Color.Lerp(warnaTeksAwal, warnaTeksAkhir, persenFade);

            float persenZoom = Mathf.Clamp01(waktu / durasiZoom);
            if (rectPopCat != null) rectPopCat.localScale = Vector3.Lerp(Vector3.zero, Vector3.one * skalaMaksimal, persenZoom);

            yield return null;
        }

        if (backgroundLose != null) backgroundLose.color = warnaAkhir;
        if (teksKalah != null) teksKalah.color = warnaTeksAkhir;
        if (rectPopCat != null) rectPopCat.localScale = Vector3.one * skalaMaksimal;

        StartCoroutine(AnimasiTeksTitik());

        if (!sedangDiKardus && spawnerCache != null)
        {
            spawnerCache.SpawnUbiJauhDariKardus();
        }

        yield return new WaitForSeconds(durasiLompat + 0.2f);
        isKebalJebakan = false;
        Time.timeScale = 0f;
    }

    IEnumerator AnimasiTeksTitik()
    {
        int jumlahSiklus = 0;
        string teksDasar = "yahh ketangkep";
        WaitForSecondsRealtime jeda = new WaitForSecondsRealtime(0.4f);

        while (true)
        {
            if (teksKalah != null) teksKalah.text = teksDasar;
            yield return jeda;
            if (teksKalah != null) teksKalah.text = teksDasar + ".";
            yield return jeda;
            if (teksKalah != null) teksKalah.text = teksDasar + "..";
            yield return jeda;
            if (teksKalah != null) teksKalah.text = teksDasar + "...";
            yield return jeda;

            jumlahSiklus++;
            if (jumlahSiklus == 2)
            {
                if (tombolMainLagi != null) tombolMainLagi.SetActive(true);
                if (tombolKeluar != null) tombolKeluar.SetActive(true);
            }
        }
    }

    void KembaliMukaNormal()
    {
        if (!isGameOver && !sedangDiKardus && !isTerjebak && sr != null && sr.sprite != spriteTerjebak)
        {
            sr.sprite = spriteNormal;
            sr.color = warnaNormal;
        }
    }

    // Fungsi Pembantu Mematikan Video + Suara
    void MatikanVideo(VideoPlayer vp, GameObject kontainer)
    {
        if (vp != null && vp.isPlaying) vp.Stop();
        if (kontainer != null)
        {
            MeshRenderer mr = kontainer.GetComponent<MeshRenderer>();
            if (mr != null) mr.enabled = false;
            kontainer.SetActive(false);

            // --- EKSEKUSI MATIKAN SUARA ---
            AudioSource audioPendamping = kontainer.GetComponent<AudioSource>();
            if (audioPendamping != null)
            {
                audioPendamping.Stop();
            }
        }
    }

    // Fungsi Pembantu Menyalakan Video + Suara
    void PutarVideoAman(VideoPlayer vp, GameObject kontainer)
    {
        if (vp == null || kontainer == null) return;
        
        kontainer.SetActive(true);
        vp.Prepare();
        
        // Gunakan event delegate agar WebGL tidak hang menunggu
        vp.prepareCompleted += (source) => 
        {
            source.Play();
            MeshRenderer mr = kontainer.GetComponent<MeshRenderer>();
            if (mr != null) mr.enabled = true;

            // --- EKSEKUSI NYALAKAN SUARA BERSAMAAN ---
            AudioSource audioPendamping = kontainer.GetComponent<AudioSource>();
            if (audioPendamping != null)
            {
                audioPendamping.Play();
            }
        };
    }

    void MenangDong()
    {
        if (isGameOver) return;

        isGameOver = true;
        sedangDiKardus = false;
        sedangStealth = false;
        sudahMakanUbi = false;

        if (BGMManager.instance != null) BGMManager.instance.MainkanMusikMenang();
        if (audioKucel != null) audioKucel.Stop();

        MatikanVideo(pemutarVideoMeme, objekVideoMeme);

        if (sr != null)
        {
            sr.enabled = true;
            sr.color = warnaNormal;
            if (spriteWin != null) sr.sprite = spriteWin;
        }

        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;
        CancelInvoke();
        Invoke(nameof(TampilWinPanel), 1.5f);
    }

    void TampilWinPanel()
    {
        if (tombolMainLagiWin != null) tombolMainLagiWin.SetActive(false);
        if (tombolKeluarWin != null) tombolKeluarWin.SetActive(false);

        if (winPanel != null) winPanel.SetActive(true);
        Time.timeScale = 0f;

        if (teksMenang != null) StartCoroutine(EfekTeksMenangKedip());
        StartCoroutine(JedaTombolWin());
    }

    IEnumerator JedaTombolWin()
    {
        yield return new WaitForSecondsRealtime(3.2f);
        if (tombolMainLagiWin != null) tombolMainLagiWin.SetActive(true);
        if (tombolKeluarWin != null) tombolKeluarWin.SetActive(true);
    }

    IEnumerator EfekTeksMenangKedip()
    {
        float kecepatanKedip = 2.5f;
        while (true)
        {
            float alpha = Mathf.PingPong(Time.unscaledTime * kecepatanKedip, 1f);
            teksMenang.color = new Color(teksMenang.color.r, teksMenang.color.g, teksMenang.color.b, alpha);
            yield return null;
        }
    }

    public void KembaliKeMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void UlangiGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void KeluarGame() => Application.Quit();

    public void MasukKolam(float multiplier)
    {
        if (sedangDiKolam) return;

        sedangDiKolam = true;
        baseY = transform.position.y;
        poolEntryTime = Time.time;

        kecepatanNormal = kecepatanSaatIni;
        kecepatanSaatIni *= multiplier;
    }

    public void KeluarKolam()
    {
        if (!sedangDiKolam) return;

        sedangDiKolam = false;
        transform.rotation = Quaternion.identity;
        kecepatanSaatIni = moveSpeed;
    }

    public void TerlemparBom(float tinggi, float jarak)
    {
        if (isTerjebak) return;
        StartCoroutine(AnimasiTerlemparBom(tinggi, jarak));
    }

    IEnumerator AnimasiTerlemparBom(float tinggi, float jarak)
    {
        CancelInvoke();
        moveInput = Vector2.zero;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        bool lagiDikejar = false;
        if (semuaPicoCache != null)
        {
            foreach (RivalCatFSM pico in semuaPicoCache)
            {
                if (pico != null && pico.statusSaatIni == RivalCatFSM.StatusPico.Mengejar)
                {
                    lagiDikejar = true;
                    break;
                }
            }
        }

        if (lagiDikejar && BGMManager.instance != null) BGMManager.instance.StopBGMGameplay();
        else if (BGMManager.instance != null) BGMManager.instance.PauseBGM();

        isKebalJebakan = true;
        isTerjebak = true;

        if (sedangDiKardus && kardusTempatSembunyi != null)
        {
            Vector3 posisiCopot = transform.position;
            posisiCopot.z = kardusTempatSembunyi.transform.position.z;
            kardusTempatSembunyi.transform.position = posisiCopot;
            kardusTempatSembunyi.transform.rotation = Quaternion.identity;
            kardusTempatSembunyi.SetActive(true);
            kardusTempatSembunyi = null;
        }

        sedangDiKardus = false;
        sedangStealth = false;
        sudahMakanUbi = false;
        
        MatikanVideo(pemutarVideoMeme, objekVideoMeme);
        PutarVideoAman(pemutarVideoBom, objekVideoBom);

        isJumping = true;
        isGrounded = false;

        Vector2 posisiAwalBase = transform.position;
        Vector3 posisiAwalVideoBom = objekVideoBom != null ? objekVideoBom.transform.localPosition : Vector3.zero;

        float arahMundur = transform.localScale.x > 0 ? -1f : 1f;
        float jarakPentalan = Mathf.Max(jarak, 3.5f);

        Vector2 targetPosisiBase = posisiAwalBase + new Vector2(arahMundur * jarakPentalan, 0);

        targetPosisiBase.x = Mathf.Clamp(targetPosisiBase.x, minX, maxX);
        targetPosisiBase.y = Mathf.Clamp(targetPosisiBase.y, minY, maxY);

        float waktu = 0f;
        float durasiTerpental = 0.35f;

        while (waktu < durasiTerpental)
        {
            waktu += Time.deltaTime;
            float progress = waktu / durasiTerpental;
            float progressHorizontal = progress * (2f - progress);

            float busurRendah = tinggi * 0.3f;
            float heightFormula = Mathf.Sin(progress * Mathf.PI) * busurRendah;

            if (objekVideoBom != null && objekVideoBom.activeSelf) 
                objekVideoBom.transform.localPosition = posisiAwalVideoBom + new Vector3(0, heightFormula, 0);

            Vector2 posisiBaru = Vector2.Lerp(posisiAwalBase, targetPosisiBase, progressHorizontal);
            transform.position = new Vector3(posisiBaru.x, posisiBaru.y + heightFormula, transform.position.z);

            yield return null;
        }

        transform.position = new Vector3(targetPosisiBase.x, targetPosisiBase.y, transform.position.z);

        if (objekVideoBom != null) objekVideoBom.transform.localPosition = posisiAwalVideoBom;

        isJumping = false;
        isGrounded = true;

        StartCoroutine(JedaSpawnUbiAman());

        yield return new WaitForSeconds(1.5f);

        MatikanVideo(pemutarVideoBom, objekVideoBom);

        if (BGMManager.instance != null) BGMManager.instance.ResumeBGM();

        if (rb != null)
        {
            rb.position = targetPosisiBase;
            rb.bodyType = RigidbodyType2D.Dynamic;
        }

        moveInput = Vector2.zero;
        isTerjebak = false;

        yield return new WaitForSeconds(0.5f);
        isKebalJebakan = false;
    }

    public IEnumerator KenaUlar()
    {
        isTerjebak = true;

        if (sedangDiKardus && kardusTempatSembunyi != null)
        {
            Vector3 posisiCopot = transform.position;
            posisiCopot.z = kardusTempatSembunyi.transform.position.z;
            kardusTempatSembunyi.transform.position = posisiCopot;
            kardusTempatSembunyi.transform.rotation = Quaternion.identity;
            kardusTempatSembunyi.SetActive(true);
            kardusTempatSembunyi = null;
        }

        // --- TAMBAHAN KUNCI: BATALKAN EFEK STEALTH ---
        sedangDiKardus = false;
        sedangStealth = false;
        sudahMakanUbi = false;

        // Matikan efek video lainnya
        MatikanVideo(pemutarVideoMeme, objekVideoMeme);
        MatikanVideo(pemutarVideoBom, objekVideoBom);

        // Putar video ketakutan
        PutarVideoAman(pemutarVideoTakut, objekVideoTakut);

        yield return new WaitForSeconds(3f);

        isTerjebak = false;
        MatikanVideo(pemutarVideoTakut, objekVideoTakut);
    }

    void UpdateVisuals()
    {
        if (sr == null || isGameOver) return;

        if (sedangKenaKentut)
        {
            sr.enabled = false;
        }
        else if (isTerjebak)
        {
            if (sr.sprite == spriteTerjebak) sr.enabled = true;
            else sr.enabled = false;
        }
        else if (sedangDiKardus)
        {
            sr.enabled = true;
            if (sr.sprite != spriteSembunyi) sr.sprite = spriteSembunyi;
        }
        else if (sudahMakanUbi)
        {
            sr.enabled = false;
        }
        else
        {
            sr.enabled = true;
        }
    }

    public void ReaksiJijik()
    {
        if (!sedangKenaKentut && !isTerjebak)
        {
            StartCoroutine(ProsesKenaKentut());
        }
    }

    IEnumerator ProsesKenaKentut()
    {
        sedangKenaKentut = true;

        MatikanVideo(pemutarVideoMeme, objekVideoMeme);
        PutarVideoAman(pemutarVideoTakut, objekVideoTakut);

        yield return new WaitForSeconds(2f);

        sedangKenaKentut = false;

        if (!isTerjebak)
        {
            MatikanVideo(pemutarVideoTakut, objekVideoTakut);
        }
    }

    IEnumerator JedaSpawnUbiAman()
    {
        yield return new WaitForSeconds(0.5f); 
        
        if (!sedangDiKardus && spawnerCache != null)
        {
            spawnerCache.SpawnUbiJauhDariKardus();
        }
    }
}