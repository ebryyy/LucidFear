using UnityEngine;

public class Pil : MonoBehaviour
{
    public float enerjiMiktari = 30f;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            FenerKontrol fener = other.GetComponent<FenerKontrol>();

            if (fener == null)
            {
                fener = other.GetComponentInChildren<FenerKontrol>();
            }

            if (fener != null)
            {
                fener.PilEkle(enerjiMiktari);
                Destroy(gameObject);
            }
        }
    }
}