using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
using TMPro;
using System.Collections;

public class MenuManager : MonoBehaviour
{
    [Header("Pengaturan Audio")]
    public AudioSource audioLoading;

    [Header("Panel & UI")]
    public GameObject settingsPanel;
    public GameObject levelPanel;
    public GameObject loadingPanel;
    public Slider sliderLoading;
    public TextMeshProUGUI loadingText;

    [Header("Video")]
    public VideoPlayer videoLoading;

    [Header("Pengaturan Animasi Loading")]
    [Tooltip("Semakin kecil nilainya, semakin lambat slider naiknya")]
    public float kecepatanSliderAnimasi = 0.5f; 

    // --- CACHING OPTIMASI WEBGL ---
    private WaitForSecondsRealtime jedaTeksLoading = new WaitForSecondsRealtime(0.5f);

    void Start()
    {
        if (loadingPanel != null) loadingPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (levelPanel != null) levelPanel.SetActive(false);

        if (sliderLoading != null) sliderLoading.value = 0f;
        if (loadingText != null) loadingText.text = "Loading";

        if (videoLoading != null)
        {
            videoLoading.Stop();
            videoLoading.isLooping = true;
        }

        if (audioLoading != null) audioLoading.Stop();
    }

    // --- FUNGSI TOMBOL PANEL ---
    public void BukaPilihLevel()
    {
        if (levelPanel != null) levelPanel.SetActive(true);
    }

    public void BukaPengaturan()
    {
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    public void TutupPengaturan()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    public void KembaliKeMenuDariLevel()
    {
        if (levelPanel != null) levelPanel.SetActive(false);
    }

    // --- FUNGSI TOMBOL PLAY ---
    public void MulaiMain()
    {
        StartCoroutine(LoadSceneAsinkron("Gameplay"));
    }

    public void MainkanEasy()
    {
        Time.timeScale = 1f;
        if (levelPanel != null) levelPanel.SetActive(false);
        StartCoroutine(LoadSceneAsinkron("GameplayEasy"));
    }

    public void MainkanMedium()
    {
        Time.timeScale = 1f;
        if (levelPanel != null) levelPanel.SetActive(false);
        StartCoroutine(LoadSceneAsinkron("GameplayMedium"));
    }

    public void MainkanHard()
    {
        Time.timeScale = 1f;
        if (levelPanel != null) levelPanel.SetActive(false);
        StartCoroutine(LoadSceneAsinkron("GameplayHard"));
    }

    public void PilihLevel(int levelIndex)
    {
        Time.timeScale = 1f;
        if (levelPanel != null) levelPanel.SetActive(false);
        StartCoroutine(LoadSceneAsinkron(levelIndex));
    }

    // --- SISTEM LOADING ASINKRON ---
    IEnumerator LoadSceneAsinkron(string sceneName)
    {
        yield return MulaiProsesLoading();
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        yield return JalankanProgressLoading(operation);
    }

    IEnumerator LoadSceneAsinkron(int sceneIndex)
    {
        yield return MulaiProsesLoading();
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneIndex);
        yield return JalankanProgressLoading(operation);
    }

    IEnumerator MulaiProsesLoading()
    {
        if (loadingPanel != null) loadingPanel.SetActive(true);
        if (sliderLoading != null) sliderLoading.value = 0f;
        if (loadingText != null) loadingText.text = "Loading";
        if (audioLoading != null) audioLoading.Play();

        if (videoLoading != null)
        {
            videoLoading.Stop();
            videoLoading.Prepare();
            
            while (!videoLoading.isPrepared)
            {
                yield return null;
            }

            videoLoading.isLooping = true;
            videoLoading.Play();
        }
    }

    // --- PERUBAHAN UTAMA UNTUK LOADING SMOOTH ---
    IEnumerator JalankanProgressLoading(AsyncOperation operation)
    {
        // Cegah scene pindah otomatis
        operation.allowSceneActivation = false;
        Coroutine teksAnim = StartCoroutine(AnimasiTeksLoading());

        // Target maksimal dari operasi internal Unity adalah 0.9
        // Kita loop selama slider kita secara visual belum sampai 1 (penuh)
        while (sliderLoading.value < 1f)
        {
            float targetProgress = Mathf.Clamp01(operation.progress / 0.9f);

            if (sliderLoading != null)
            {
                // Ini yang bikin pergerakan halus (nggak loncat)
                sliderLoading.value = Mathf.MoveTowards(sliderLoading.value, targetProgress, kecepatanSliderAnimasi * Time.deltaTime);
            }

            yield return null;
        }

        // Tahan sedikit biar pemain bisa lihat slidernya penuh 100%
        // (Kamu sebelumnya pakai 5 detik, saya ubah sedikit biar gak kelamaan nunggu)
        yield return new WaitForSecondsRealtime(1.5f);

        // Setelah animasi slider penuh dan ditahan bentar, baru scene-nya pindah!
        operation.allowSceneActivation = true;
        if (teksAnim != null) StopCoroutine(teksAnim);
    }

    IEnumerator AnimasiTeksLoading()
    {
        while (true)
        {
            if (loadingText != null)
            {
                loadingText.text = "Loading.";
                yield return jedaTeksLoading;
                loadingText.text = "Loading..";
                yield return jedaTeksLoading;
                loadingText.text = "Loading...";
                yield return jedaTeksLoading;
            }
            else
            {
                yield return null;
            }
        }
    }

    public void KembaliKeMainMenu()
    {
        Time.timeScale = 1f;
        StopAllCoroutines();

        if (audioLoading != null) audioLoading.Stop();
        if (videoLoading != null) videoLoading.Stop();

        SceneManager.LoadScene("MainMenu");
    }

    public void KeluarKeMenu()
    {
        KembaliKeMainMenu();
    }
}