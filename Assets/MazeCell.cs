using UnityEngine;

public class MazeCell : MonoBehaviour
{
    [Header("Duvar Objeleri")]
    // Inspector'da buraya ilgili duvarlarý sürükle
    public GameObject topWall;
    public GameObject bottomWall;
    public GameObject leftWall;
    public GameObject rightWall;

    // Bu hücre daha önce ziyaret edildi mi?
    public bool IsVisited { get; set; } = false;

    // Duvarlarý yok etme fonksiyonlarý
    public void RemoveTopWall() => topWall.SetActive(false);
    public void RemoveBottomWall() => bottomWall.SetActive(false);
    public void RemoveLeftWall() => leftWall.SetActive(false);
    public void RemoveRightWall() => rightWall.SetActive(false);
}