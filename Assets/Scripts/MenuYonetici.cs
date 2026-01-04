using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuYonetici : MonoBehaviour
{
    public void OyunaBasla()
    {
        SceneManager.LoadScene(1);
    }

    public void OyundanCik()
    {
        Application.Quit();
    }
}