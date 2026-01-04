using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class Cutscene : MonoBehaviour
{
    [Header("Referanslar")]
    public Transform anaKamera;
    public Image gozKapaklari;
    public string Scene; 

    [Header("Sesler")]
    public AudioSource odaSesi;

    [Header("Ayarlar")]
    public float bakisAcisi = 30f;

    void Start()
    {
        gozKapaklari.color = new Color(0, 0, 0, 0);
        StartCoroutine(GecisAkisi());
    }

    IEnumerator GecisAkisi()
    {
        yield return new WaitForSeconds(1f);
        yield return StartCoroutine(KameraDondur(Quaternion.Euler(0, bakisAcisi, 5), 2.5f));
        yield return StartCoroutine(KameraDondur(Quaternion.Euler(0, -bakisAcisi, -5), 3f)); 
        yield return StartCoroutine(KameraDondur(Quaternion.Euler(0, 0, 0), 1.5f)); 

        float zaman = 0f;
        float sure = 2.5f;
        while (zaman < sure)
        {
            zaman += Time.deltaTime;
            float oran = zaman / sure;
            gozKapaklari.color = new Color(0, 0, 0, oran);
            if (odaSesi) odaSesi.volume = 1f - oran;
            yield return null;
        }

        SceneManager.LoadScene(Scene);
    }

    IEnumerator KameraDondur(Quaternion hedef, float zaman)
    {
        Quaternion baslangic = anaKamera.localRotation;
        float gecenSure = 0f;
        while (gecenSure < zaman)
        {
            anaKamera.localRotation = Quaternion.Slerp(baslangic, hedef, gecenSure / zaman);
            gecenSure += Time.deltaTime;
            yield return null;
        }
        anaKamera.localRotation = hedef;
    }
}