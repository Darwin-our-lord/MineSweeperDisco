using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    [SerializeField] int boombsAmount;

    [SerializeField] GameObject tilePrefab;
    void Start()
    {
        GenerateWorld(10, 10);
    }
    public void GenerateWorld(int width, int height)
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Instantiate(tilePrefab, new Vector3(x, y), Quaternion.identity);
            }
        }
    }


}
