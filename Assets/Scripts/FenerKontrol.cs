using UnityEngine;
using UnityEngine.UI;

public class FenerKontrol : MonoBehaviour
{
    [Header("Ayarlar")]
    public Light fenerIsigi;
    public float maxPilOmru = 100f;
    public float azalmaHizi = 5f;

    [Header("UI")]
    public Image fenerBar;

    private float guncelPil;
    private bool fenerAcikMi = false;

    void Start()
    {
        guncelPil = maxPilOmru;
        fenerAcikMi = false;
        if (fenerIsigi != null) fenerIsigi.enabled = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (guncelPil > 0)
            {
                fenerAcikMi = !fenerAcikMi;
                if (fenerIsigi != null) fenerIsigi.enabled = fenerAcikMi;
            }
        }

        if (fenerAcikMi)
        {
            if (guncelPil > 0)
            {
                guncelPil -= azalmaHizi * Time.deltaTime;
            }
            else
            {
                guncelPil = 0;
                fenerAcikMi = false;
                if (fenerIsigi != null) fenerIsigi.enabled = false;
            }
        }

        if (fenerBar != null)
        {
            fenerBar.fillAmount = guncelPil / maxPilOmru;
        }
    }

    public void PilEkle(float miktar)
    {
        guncelPil += miktar;
        if (guncelPil > maxPilOmru) guncelPil = maxPilOmru;
    }
}