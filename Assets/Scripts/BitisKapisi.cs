using UnityEngine;
using UnityEngine.SceneManagement;

public class BitisKapisi : MonoBehaviour
{
    public string finalSahneIsmi = "Cutscene2";

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Oyun Bitti! Final Sahnesine geçiliyor...");
            SceneManager.LoadScene(finalSahneIsmi);
        }
    }
}