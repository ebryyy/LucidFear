using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using System.Collections;

public class ZemheriTakip : MonoBehaviour
{
    [Header("Hedef ve Hýz")]
    public Transform hedefOyuncu;
    public float yakalamaMesafesi = 2.0f;
    public float kosmaHizi = 6.5f;

    [Header("Jumpscare Ayarlarý")]
    public Transform jumpscareNoktasi;
    public AudioClip jumpscareSesi;
    public MonoBehaviour oyuncuScripti; 

    [Header("Zamanlama")]
    public float sahneAcilisBeklemesi = 2.0f;
    public float ilkBagirmaSuresi = 2.5f;
    public float ciglikAtmaSikligi = 2.5f;

    Animator anim;
    NavMeshAgent agent;
    AudioSource sesKaynagi;
    bool kovaliyorMu = false;
    bool oyunBittiMi = false;

    void Start()
    {
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        sesKaynagi = GetComponent<AudioSource>();

        if (agent != null) agent.isStopped = true;

        StartCoroutine(KabusBaslasin());
    }

    IEnumerator KabusBaslasin()
    {
        yield return new WaitForSeconds(sahneAcilisBeklemesi);
        SesCal(sesKaynagi.clip);
        yield return new WaitForSeconds(ilkBagirmaSuresi);

        anim.SetBool("Run", true);

        if (agent != null)
        {
            agent.isStopped = false;
            agent.speed = kosmaHizi;
        }

        kovaliyorMu = true;
        StartCoroutine(SurekliBagir());
    }

    IEnumerator SurekliBagir()
    {
        while (kovaliyorMu && !oyunBittiMi)
        {
            yield return new WaitForSeconds(ciglikAtmaSikligi);
            if (!oyunBittiMi) SesCal(sesKaynagi.clip);
        }
    }

    void SesCal(AudioClip klip)
    {
        if (sesKaynagi != null && klip != null)
        {
            sesKaynagi.PlayOneShot(klip);
        }
    }

    void Update()
    {
        if (oyunBittiMi) return;

        if (kovaliyorMu && agent != null && hedefOyuncu != null)
        {
            agent.SetDestination(hedefOyuncu.position);
            float mesafe = Vector3.Distance(transform.position, hedefOyuncu.position);
            if (mesafe <= yakalamaMesafesi)
            {
                StartCoroutine(JumpscareYap());
            }
        }
    }



    IEnumerator JumpscareYap()
    {
        oyunBittiMi = true;
        kovaliyorMu = false;


        if (hedefOyuncu.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.isKinematic = true;      
            rb.velocity = Vector3.zero; 
        }

        if (hedefOyuncu.TryGetComponent<CharacterController>(out CharacterController cc))
        {
            cc.enabled = false;
        }

        if (oyuncuScripti != null) oyuncuScripti.enabled = false;


        if (agent != null) agent.enabled = false;

        foreach (Collider c in GetComponentsInChildren<Collider>())
        {
            c.enabled = false;
        }

        anim.SetBool("Run", false);

        transform.position = jumpscareNoktasi.position;
        transform.LookAt(hedefOyuncu.position);

        Vector3 euler = transform.rotation.eulerAngles;
        transform.rotation = Quaternion.Euler(0, euler.y, 0);

        if (sesKaynagi != null) sesKaynagi.Stop();
        SesCal(jumpscareSesi);

        yield return new WaitForSeconds(2.0f);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}