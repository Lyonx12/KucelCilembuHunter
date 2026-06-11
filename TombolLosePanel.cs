using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections; // Wajib ditambahkan untuk Coroutine

public class TombolLosePanel : MonoBehaviour
{
    public void RestartLevel()
    {
        // Kembalikan waktu ke normal jika sebelumnya game over (pause)
        Time.timeScale = 1f;
        
        // Jalankan proses muat ulang secara asinkron (Anti-Freeze)
        StartCoroutine(LoadSceneAsinkron(SceneManager.GetActiveScene().buildIndex));
    }

    public void KeMainMenu()
    {
        Time.timeScale = 1f;
        
        // Pindah ke Main Menu secara asinkron (Anti-Freeze)
        StartCoroutine(LoadSceneAsinkron("MainMenu"));
    }

    // --- COROUTINE OPTIMASI WEBGL ---

    // Versi menerima Nomor Index Scene (Untuk Restart)
    private IEnumerator LoadSceneAsinkron(int sceneIndex)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneIndex);
        
        // Biarkan Unity mencicil loading di latar belakang
        while (!operation.isDone)
        {
            yield return null;
        }
    }

    // Versi menerima Nama Scene (Untuk Ke Main Menu)
    private IEnumerator LoadSceneAsinkron(string sceneName)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        
        while (!operation.isDone)
        {
            yield return null;
        }
    }
}