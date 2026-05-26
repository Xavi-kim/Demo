using UnityEngine;

public class GridManager : MonoBehaviour
{
    public int width = 5;
    public int height = 7;

    public GameObject cellPrefab;

    public float spacing = 1.1f;

    void Start()
    {
        GenerateGrid();
    }

    void GenerateGrid()
    {
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Vector3 position = new Vector3(
                    x * spacing,
                    y * spacing,
                    0
                );

                Instantiate(cellPrefab, position, Quaternion.identity);
            }
        }
    }
}