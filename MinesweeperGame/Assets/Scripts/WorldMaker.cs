
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldMaker : MonoBehaviour
{
    public static WorldMaker instance;

    [SerializeField] GameObject tilePrefab;
    [SerializeField] GameObject undiscoveredTilePrefab;

    [SerializeField] int radius = 5;
    public int Radius => radius; //radius but for other scripts to access it without being able to change it:D

    [Header("Minesweeper")]
    [SerializeField, Range(0.1f, 0.35f)] float bombChance = 0.18f;
    [SerializeField] int seed = 0; // 0 means random seed
    [SerializeField] float revealDelay = 0.1f;

    [Header("Delay stuff")]
    [SerializeField, Min(1)] int discoveredPositionsPerFrame = 1;
    [SerializeField, Min(1)] int undiscoveredPositionsPerFrame = 50;

    private static readonly Vector2Int[] Directions =
    {
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.left,
        Vector2Int.right
    };

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Debug.LogError("Multiple WorldMaker instances detected!");
            Destroy(gameObject);
            return;
        }

        int finalSeed = seed != 0 ? seed : Random.Range(1, int.MaxValue);

        Tile.ResetWorld(tilePrefab, undiscoveredTilePrefab, bombChance, finalSeed);
        Tile.RevealDelay = revealDelay;

        StartCoroutine(CreateArea(Vector3.one));
        StartCoroutine(CreateArea(null, true));
    }

    public void ChangeRadius(int newRadius)
    {
        radius = newRadius;
    }

    //Checks whether a position is inside the allowed generation area
    private bool IsValidPosition(Vector2Int pos, bool isUndiscovered, int generationRadius)
    {
        int outerRadius = generationRadius + (isUndiscovered ? 10 : 0);

        //Outside the outer bounds
        if (Mathf.Abs(pos.x) > outerRadius || Mathf.Abs(pos.y) > outerRadius)
        {
            return false;
        }

        //outside the inner bounds
        if (isUndiscovered && Mathf.Abs(pos.x) <= generationRadius && Mathf.Abs(pos.y) <= generationRadius)
        {
            return false;
        }

        return true;
    }

    //adds a position to the queue
    private void QueuePosition(Queue<Vector2Int> queue, HashSet<Vector2Int> visited, Vector2Int pos, bool isUndiscovered, int generationRadius)
    {
        if (!IsValidPosition(pos, isUndiscovered, generationRadius)) return;

        if (visited.Add(pos)) queue.Enqueue(pos);
    }

    //creates the area of tiles starting from a given position or from the edges if no position is given!
    public IEnumerator CreateArea(Vector3? Startpos = null, bool isUndiscovered = false)
    {
        int generationRadius = Mathf.Max(0, radius);

        Queue<Vector2Int> positions = new Queue<Vector2Int>();
        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();

        if (Startpos.HasValue)
        {
            Vector2Int start = new Vector2Int(Mathf.RoundToInt(Startpos.Value.x), Mathf.RoundToInt(Startpos.Value.y));

            QueuePosition(positions, visited, start, isUndiscovered, generationRadius);
        }
        else if (isUndiscovered)
        {
            QueuePosition(positions, visited, new Vector2Int(generationRadius + 9, 0), true, generationRadius);

            QueuePosition(positions, visited, new Vector2Int(-generationRadius - 9, 0), true, generationRadius);
        }
        else
        {
            QueuePosition(positions, visited, new Vector2Int(generationRadius - 1, 0), false, generationRadius);

            QueuePosition(positions, visited, new Vector2Int(-generationRadius + 1, 0),false, generationRadius);
        }

        int positionsPerFrame = isUndiscovered ? Mathf.Max(1, undiscoveredPositionsPerFrame * (radius/5)) : Mathf.Max(1, discoveredPositionsPerFrame * (radius/5));

        int positionsProcessed = 0;

        //actually generate the area
        while (positions.Count > 0)
        {
            Vector2Int gridPos = positions.Dequeue();

            if (!Tile.Exists(gridPos))
            {
                Tile.GetOrCreate(gridPos, isUndiscovered);

                positionsProcessed++;

                if (positionsProcessed >= positionsPerFrame)
                {
                    positionsProcessed = 0;
                    yield return null;
                }
            }

            foreach (Vector2Int direction in Directions)
            {
                Vector2Int neighbour = gridPos + direction;

                QueuePosition(positions, visited, neighbour, isUndiscovered, generationRadius);
            }
        }
    }

    List<Vector3> deletedRevealed = new List<Vector3>();

    public void RestoreDeletedRevealed()
    {
        foreach (Vector3 pos in deletedRevealed)
        {
            Tile tile = Tile.GetOrCreate(Vector2Int.RoundToInt(pos));
            tile.RevealSelf(false);
        }

        deletedRevealed.Clear();
    }

    public void DeleteUnDiscovered()
    {
        foreach (Tile tile in FindObjectsByType<Tile>())
        {
            if (tile == null)
                continue;

            if (tile.gameObject.name.Contains("UndiscoveredTile"))
            {
                if (tile.IsRevealed)
                {
                    deletedRevealed.Add(tile.transform.position);
                }

                Tile.RemoveTile(tile);
                Destroy(tile.gameObject);
            }
        }

        RestoreDeletedRevealed();
    }
}
