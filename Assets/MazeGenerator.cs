using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MazeGenerator : MonoBehaviour
{
    [Header("Ayarlar")]
    public MazeCell cellPrefab; // Oluþturduðun MazeCell Prefab'ini buraya sürükle
    public int width = 5;      // Geniþlik
    public int height = 5;     // Yükseklik
    public float cellSize = 2.5f; // Hücrelerin boyutu (Duvarlarýn arasý ne kadarsa o kadar yap)

    private MazeCell[,] grid;   // Haritayý tutan dizi

    void Start()
    {
        // Oyunu baþlatýnca labirenti kurmaya baþla
        StartCoroutine(GenerateMaze());
    }

    IEnumerator GenerateMaze()
    {
        // 1. ADIM: Izgarayý (Grid) oluþtur ve hücreleri diz
        grid = new MazeCell[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // Hücreyi hesaplanan pozisyona yerleþtir
                Vector3 pos = new Vector3(x * cellSize, 0, y * cellSize);
                MazeCell newCell = Instantiate(cellPrefab, pos, Quaternion.identity);

                // Hiyerarþi kirlenmesin diye bu objenin altýna al
                newCell.transform.parent = transform;
                newCell.name = $"Cell_{x}_{y}";

                grid[x, y] = newCell;
            }
        }

        // 2. ADIM: Labirent Algoritmasý (Recursive Backtracker)
        List<Vector2Int> stack = new List<Vector2Int>();

        // Baþlangýç noktasý (0,0)
        Vector2Int currentPos = new Vector2Int(0, 0);
        grid[currentPos.x, currentPos.y].IsVisited = true;
        stack.Add(currentPos);

        // Stack boþalana kadar devam et
        while (stack.Count > 0)
        {
            // Þu anki hücrenin ziyaret edilmemiþ komþularýný bul
            List<int> neighbors = GetUnvisitedNeighbors(currentPos.x, currentPos.y);

            if (neighbors.Count > 0)
            {
                // Rastgele bir komþu seç
                int randomDir = neighbors[Random.Range(0, neighbors.Count)];

                // Seçilen yöne göre duvarlarý kaldýr ve yeni konumu belirle
                Vector2Int nextPos = currentPos;

                switch (randomDir)
                {
                    case 1: // Yukarý (Top)
                        grid[currentPos.x, currentPos.y].RemoveTopWall();
                        nextPos.y += 1;
                        grid[nextPos.x, nextPos.y].RemoveBottomWall(); // Gittiðimiz yerin alt duvarýný da kaldýr
                        break;
                    case 2: // Aþaðý (Bottom)
                        grid[currentPos.x, currentPos.y].RemoveBottomWall();
                        nextPos.y -= 1;
                        grid[nextPos.x, nextPos.y].RemoveTopWall();
                        break;
                    case 3: // Sol (Left)
                        grid[currentPos.x, currentPos.y].RemoveLeftWall();
                        nextPos.x -= 1;
                        grid[nextPos.x, nextPos.y].RemoveRightWall();
                        break;
                    case 4: // Sað (Right)
                        grid[currentPos.x, currentPos.y].RemoveRightWall();
                        nextPos.x += 1;
                        grid[nextPos.x, nextPos.y].RemoveLeftWall();
                        break;
                }

                // Yeni hücreyi ziyaret edildi iþaretle ve stack'e ekle
                grid[nextPos.x, nextPos.y].IsVisited = true;
                stack.Add(nextPos);
                currentPos = nextPos;

                // Oluþumu izlemek istersen bu satýrý aç (yavaþlatýr)
                // yield return new WaitForSeconds(0.05f); 
            }
            else
            {
                // Gidecek yer yoksa geri dön (Backtrack)
                stack.RemoveAt(stack.Count - 1);
                if (stack.Count > 0)
                {
                    currentPos = stack[stack.Count - 1];
                }
            }
        }

        yield return null;
    }

    // Komþu bulma yardýmcýsý
    List<int> GetUnvisitedNeighbors(int x, int y)
    {
        List<int> neighbors = new List<int>();

        // 1: Top, 2: Bottom, 3: Left, 4: Right

        // Yukarý kontrol
        if (y + 1 < height && !grid[x, y + 1].IsVisited) neighbors.Add(1);
        // Aþaðý kontrol
        if (y - 1 >= 0 && !grid[x, y - 1].IsVisited) neighbors.Add(2);
        // Sol kontrol
        if (x - 1 >= 0 && !grid[x - 1, y].IsVisited) neighbors.Add(3);
        // Sað kontrol
        if (x + 1 < width && !grid[x + 1, y].IsVisited) neighbors.Add(4);

        return neighbors;
    }
}