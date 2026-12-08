using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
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
        Tile.ResetWorld(tilePrefab, undiscoveredTilePrefab, bombChance, finalSeed);
        Tile.RevealDelay = revealDelay;

        StartCoroutine(CreateArea(Vector3.one));
        StartCoroutine(CreateArea(null, true));
    }
    public void ChangeRadius(int newRadius)
    {
        radius = newRadius;
    }

    public IEnumerator CreateArea(Vector3? Startpos = null, bool isUndiscovered = false)
    {
        if(Startpos == null)
        {
            if(isUndiscovered) Startpos = new Vector2(radius + 10 - 1, 0);
            else Startpos = new Vector2(radius - 1, 0);

            if(isUndiscovered) StartCoroutine(CreateArea(new Vector2(-radius -10 + 1, 0), isUndiscovered));
            else StartCoroutine(CreateArea(new Vector2(-radius + 1, 0), isUndiscovered));
        }

        Vector2Int gridPos = new Vector2Int(Mathf.RoundToInt(Startpos.Value.x), Mathf.RoundToInt(Startpos.Value.y));

        if (!Tile.Exists(gridPos))
        {
            Tile.GetOrCreate(gridPos, isUndiscovered);

            yield return new WaitForSeconds(0.05f);

            foreach (Vector2Int dir in new Vector2Int[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right })
            {
                Vector2Int neighborPos = gridPos + dir;

                bool outsideInnerBounds =
                    neighborPos.x < -radius || neighborPos.x > radius ||
                    neighborPos.y < -radius || neighborPos.y > radius;

                bool outsideOuterBounds =
                    neighborPos.x < -radius - 10 || neighborPos.x > radius + 10 ||
                    neighborPos.y < -radius - 10 || neighborPos.y > radius + 10;

                if (!isUndiscovered && outsideInnerBounds) continue;
                if (isUndiscovered) if (!outsideInnerBounds || outsideOuterBounds)continue;

                StartCoroutine(CreateArea(new Vector3(neighborPos.x, neighborPos.y, 0f), isUndiscovered));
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
            if (tile == null) continue;
            if(tile.gameObject.name.Contains("UndiscoveredTile"))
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