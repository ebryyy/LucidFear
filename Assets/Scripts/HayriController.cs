using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CharacterController))]
public class HayriController : MonoBehaviour
{
    [Header("Hayri Ayarlari")]
    public float yürümeHizi = 5f;
    public float kosmaHizi = 8f;
    public float ziplamaGucu = 5f;
    public float yercekimi = 9.81f;

    private float varsayilanZiplama;

    [Header("Stamina Ayarlari")]
    public float maxStamina = 100f;
    public float mevcutStamina;
    public float staminaHarcamaHizi = 20f;
    public float staminaDolmaHizi = 15f;
    private bool yorgunMu = false;

    [Header("UI Ayarlari")]
    public Image staminaBar;

    [Header("Kamera Ayarlari")]
    public Camera oyuncuKamerasi;
    public float mouseHassasiyeti = 2f;
    public float bakisSiniri = 80f;

    private CharacterController controller;
    private Vector3 velocity;
    private float xRotation = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        mevcutStamina = maxStamina;
        varsayilanZiplama = ziplamaGucu;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HareketEt();
        EtrafBak();
        StaminaYonetimi();
        HileKontrol();
    }

    void HileKontrol()
    {
        if (Input.GetKeyDown(KeyCode.N))
        {
            if (ziplamaGucu == 20f)
            {
                ziplamaGucu = varsayilanZiplama;
            }
            else
            {
                ziplamaGucu = 20f;
            }
        }
    }

    void HareketEt()
    {
        bool isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        bool kosmaTusuBasili = Input.GetKey(KeyCode.LeftShift);
        float anlikHiz = yürümeHizi;

        if (kosmaTusuBasili && !yorgunMu && z > 0 && mevcutStamina > 0)
        {
            anlikHiz = kosmaHizi;
            mevcutStamina -= staminaHarcamaHizi * Time.deltaTime;
        }

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * anlikHiz * Time.deltaTime);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(ziplamaGucu * 2f * yercekimi);
        }

        velocity.y -= yercekimi * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void StaminaYonetimi()
    {
        bool kosuyorMu = Input.GetKey(KeyCode.LeftShift) && Input.GetAxis("Vertical") > 0;

        if (!kosuyorMu)
        {
            mevcutStamina += staminaDolmaHizi * Time.deltaTime;
        }

        mevcutStamina = Mathf.Clamp(mevcutStamina, 0, maxStamina);

        if (mevcutStamina <= 0) yorgunMu = true;
        if (yorgunMu && mevcutStamina >= 20f) yorgunMu = false;

        if (staminaBar != null)
        {
            staminaBar.fillAmount = mevcutStamina / maxStamina;
        }
    }

    void EtrafBak()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseHassasiyeti;
        float mouseY = Input.GetAxis("Mouse Y") * mouseHassasiyeti;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -bakisSiniri, bakisSiniri);

        if (oyuncuKamerasi != null)
        {
            oyuncuKamerasi.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        }

        transform.Rotate(Vector3.up * mouseX);
    }
}