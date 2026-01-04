using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class WakeUpCutscene : MonoBehaviour
{
    [Header("Referanslar")]
    public Transform anaKamera;
    public Image gozKapaklari;
    public Transform canavarTransform;

    [Header("Ses Kaynaklarý")]
    public AudioSource fonMuzigi;
    public AudioSource nefesSesi;

    [Header("Ayarlar")]
    public float canavarYukselmeHizi = 1.2f;
    public float bakisGenisligi = 60f;
    public float bitisYuksekligi = -0.96f;

    void Start()
    {
        if (gozKapaklari != null) gozKapaklari.color = new Color(0, 0, 0, 1);
        if (fonMuzigi) fonMuzigi.Play(); 
        if (nefesSesi) nefesSesi.Play();

        StartCoroutine(CanavariYukselt());

        StartCoroutine(KameraVeGozAkisi());
    }

    IEnumerator CanavariYukselt()
    {
        while (canavarTransform.position.y < bitisYuksekligi)
        {
            Vector3 yeniPos = canavarTransform.position;
            yeniPos.y += canavarYukselmeHizi * Time.deltaTime;

            if (yeniPos.y > bitisYuksekligi) yeniPos.y = bitisYuksekligi;

            canavarTransform.position = yeniPos;
            yield return null;
        }

        yield return new WaitForSeconds(1.5f);
        gozKapaklari.color = Color.black;
    }

    IEnumerator KameraVeGozAkisi()
    {

        float zaman = 0f;
        while (zaman < 0.8f)
        {
            zaman += Time.deltaTime;
            gozKapaklari.color = new Color(0, 0, 0, 1f - (zaman / 0.8f));
            yield return null;
        }

        yield return StartCoroutine(KameraDondur(Quaternion.Euler(0, bakisGenisligi, 0), 0.7f)); 
        yield return new WaitForSeconds(0.2f); 

        yield return StartCoroutine(KameraDondur(Quaternion.Euler(0, -bakisGenisligi, 0), 0.8f)); 
        yield return new WaitForSeconds(0.2f); 

        yield return StartCoroutine(KameraDondur(Quaternion.Euler(0, 0, 0), 0.6f));
    }

    IEnumerator KameraDondur(Quaternion hedef, float sure)
    {
        Quaternion baslangic = anaKamera.localRotation;
        float gecenSure = 0f;
        while (gecenSure < sure)
        {
            anaKamera.localRotation = Quaternion.Slerp(baslangic, hedef, gecenSure / sure);
            gecenSure += Time.deltaTime;
            yield return null;
        }
        anaKamera.localRotation = hedef;
    }
}