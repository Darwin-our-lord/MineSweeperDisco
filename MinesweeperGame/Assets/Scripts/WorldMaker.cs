using System.Collections;
using UnityEngine;

public class WorldMaker : MonoBehaviour
{
    public static WorldMaker instance;

    [SerializeField] GameObject tilePrefab;

    [SerializeField] int radius = 5;
    public int Radius => radius; //radius but for other scripts to access it without being able to change it:D

    [Header("Minesweeper")]
    [SerializeField, Range(0.1f, 0.35f)] float bombChance = 0.18f;
    [SerializeField] int seed = 0; // 0 means random seed
    [SerializeField] float revealDelay = 0.1f;

    private Camera cam;
    Vector3 lastCamPos;

    private void Awake()
    {
        if (instance == null) instance = this;
        else
        {
            Debug.LogError("Multiple WorldMaker instances detected!");
            Destroy(gameObject);
        }

        int finalSeed = seed != 0 ? seed : Random.Range(1, int.MaxValue);
        Tile.ResetWorld(tilePrefab, bombChance, finalSeed);
        Tile.RevealDelay = revealDelay;

        StartCoroutine(CreateArea(Vector3.one));
    }
    public void ChangeRadius(int newRadius)
    {
        radius = newRadius;
    }

    public IEnumerator CreateArea(Vector3? edgePosition = null)
    {
        if(edgePosition == null)
        {
            edgePosition = new Vector2(radius-1, 0);

            StartCoroutine(CreateArea(new Vector2(-radius + 1, 0)));
        }

        Vector2Int gridPos = new Vector2Int(Mathf.RoundToInt(edgePosition.Value.x), Mathf.RoundToInt(edgePosition.Value.y));

        if (!Tile.Exists(gridPos))
        {
            Tile.GetOrCreate(gridPos);

            yield return new WaitForSeconds(0.1f);

            foreach (Vector2Int dir in new Vector2Int[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right })
            {
                Vector2Int neighborPos = gridPos + dir;

                if (neighborPos.x < -radius || neighborPos.x > radius || neighborPos.y < -radius || neighborPos.y > radius) continue;

                StartCoroutine(CreateArea(new Vector3(neighborPos.x, neighborPos.y, 0f)));
            }
        }
    }
}