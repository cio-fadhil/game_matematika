using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathZone : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Reload scene yang sedang aktif sekarang (restart level)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);

            // Kalau mau balik ke menu utama, ganti baris di atas dengan ini:
            // SceneManager.LoadScene("NamaSceneMenu");
        }
    }
}