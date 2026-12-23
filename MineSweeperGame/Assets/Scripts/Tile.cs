using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
public class Tile : MonoBehaviour
{
    [SerializeField] protected bool isUndiscovered; //for the transparent tiles that are outside the radius of the world


    public static GameObject Prefab;
    public static GameObject UndiscoveredPrefab;
    public static float BombChance = 0.18f;
    public static int Seed = 12345;
    public static float RevealDelay = 0.1f; // time between each "ring" of the flood reveal. Cool effect yk
    protected const int MaxFloodTiles = 5000; // safety cap so a low bomb chance can't flood forever & Kaboom the game

    protected static readonly Dictionary<Vector2Int, Tile> tiles = new Dictionary<Vector2Int, Tile>();
    protected static bool firstClickDone;
    protected static Vector2Int firstClickPos;

    protected static readonly Vector2Int[] Neighbours =
    {
        new Vector2Int(-1,  1), new Vector2Int(0,  1), new Vector2Int(1,  1),
        new Vector2Int(-1,  0),                        new Vector2Int(1,  0),
        new Vector2Int(-1, -1), new Vector2Int(0, -1), new Vector2Int(1, -1),
    };

    [Header("Sprites")]
    [SerializeField] protected Sprite hiddenSprite;
    [SerializeField] protected Sprite flagSprite;
    [SerializeField] protected Sprite bombSprite;
    [Tooltip("Element 0 = empty revealed tile, 1-8 = numbers")]
    [SerializeField] protected Sprite[] numberSprites = new Sprite[9];

    public Vector2Int GridPos { get; private set; }
    public bool IsRevealed { get; private set; }
    public bool IsFlagged { get; private set; }
    public int AdjacentBombs { get; private set; }
    public bool IsBomb => CompareTag("Bomb");

    protected SpriteRenderer sr;

    protected InputAction RevealAction;
    protected InputAction FlagAction;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip revealSound;
    [SerializeField] private AudioClip flagSound;


    public static void ResetWorld(GameObject prefab, GameObject undiscoveredPrefab, float bombChance, int seed)
    {
        Prefab = prefab;
        UndiscoveredPrefab = undiscoveredPrefab;
        BombChance = bombChance;
        Seed = seed;
        tiles.Clear();
        firstClickDone = false;
    }

    public static bool Exists(Vector2Int p) => tiles.TryGetValue(p, out Tile t) && t != null;
    private static GameObject[] customPrefabs;

    public static void SetCustomPrefabs(GameObject[] prefabs)
    {
        customPrefabs = prefabs;
    }
    public static Tile GetOrCreate(Vector2Int p, bool isUndiscovered = false, bool customTile = false)
    {
        if (tiles.TryGetValue(p, out Tile t) && t != null) return t;

        GameObject prefab = customTile && customPrefabs != null && customPrefabs.Length > 0 ? customPrefabs[Random.Range(0, customPrefabs.Length)] : (isUndiscovered ? UndiscoveredPrefab : Prefab);
        
        Tile newTile = Instantiate(prefab, new Vector3(p.x, p.y, 0f), Quaternion.identity, GameObject.FindGameObjectWithTag("TileContainer").transform).GetComponent<Tile>();

        newTile.isUndiscovered = isUndiscovered;

        return newTile;
    }

    // Decides if ANY grid position is a bomb, whether or not a tile exists there yet.
    public static bool IsBombAt(Vector2Int p)
    {
        // First click is always safe: the clicked tile and its 8 neighbours are never bombs,
        // so the first click always opens up an area.
        if (firstClickDone &&
            Mathf.Abs(p.x - firstClickPos.x) <= 1 &&
            Mathf.Abs(p.y - firstClickPos.y) <= 1)
            return false;

        return Hash01(p.x, p.y) < BombChance;
    }

    // Decides if ANY grid position is a Flag
    public static bool IsFlaggedAt(Vector2Int p)
    {
        return tiles[p].IsFlagged;
    }

    // Same (x, y, seed) always gives the same number between 0 and 1.
    protected static float Hash01(int x, int y)
    {
        unchecked
        {
            uint h = (uint)Seed;
            h ^= (uint)x * 0x27D4EB2Du;
            h = (h ^ (h >> 15)) * 0x85EBCA6Bu;
            h ^= (uint)y * 0x165667B1u;
            h = (h ^ (h >> 13)) * 0xC2B2AE35u;
            h ^= h >> 16;
            return (h & 0xFFFFFF) / 16777216f;
        }
    }

    // ================= Unity callbacks =================

    protected virtual void Awake()
    {
        RevealAction = InputSystem.actions.FindAction("Reveal", throwIfNotFound: true);
        FlagAction = InputSystem.actions.FindAction("Flag", throwIfNotFound: true);

        sr = GetComponent<SpriteRenderer>();

        GridPos = Vector2Int.RoundToInt(transform.position);
        transform.position = new Vector3(GridPos.x, GridPos.y, 0f);

        // Never allow two tiles on the same spot
        if (tiles.TryGetValue(GridPos, out Tile existing) && existing != null && existing != this)
        {
            Destroy(gameObject);
            return;
        }
        tiles[GridPos] = this;

        UpdateTag();
        RefreshVisual();
    }

    protected virtual void OnDestroy()
    {
        if (tiles.TryGetValue(GridPos, out Tile t) && t == this)
            tiles.Remove(GridPos);
    }
    public static void RemoveTile(Tile t)
    {
        if (t != null && tiles.TryGetValue(t.GridPos, out Tile existing) && existing == t)
            tiles.Remove(t.GridPos);
    }

    // Needs a Collider2D on the tile and the camera tagged "MainCamera"
    protected virtual void OnMouseOver()
    {
        if(isUndiscovered) return; // Don't allow interaction with undiscovered tiles (rasmus du holder dig bare langt væk dit "søde rare væsen")

        if (RevealAction.WasPressedThisFrame()) OnLeftClick();
        else if (FlagAction.WasPressedThisFrame()) ToggleFlag();
    }

    // ================= Gameplay =================

    protected virtual void OnLeftClick()
    {
        if (IsFlagged) return;

        if (!firstClickDone)
        {
            firstClickDone = true;
            firstClickPos = GridPos;

            // Re-tag the safe 3x3 area in case any of it was a bomb before the click
            UpdateTag();
            foreach (Vector2Int o in Neighbours)
                if (tiles.TryGetValue(GridPos + o, out Tile n) && n != null) n.UpdateTag();
        }

        if (IsBomb)
        {
            IsRevealed = true;
            RefreshVisual();
            Debug.Log("boomboom");
            return;
        }

        if (IsRevealed)
        {
            if (AdjacentBombs == CountAdjacentBombs() && CountAdjacentFlags() == AdjacentBombs)
            {
                foreach (Vector2Int o in Neighbours)
                {
                    Vector2Int p = GridPos + o;
                    if (!tiles.TryGetValue(p, out Tile n) || n == null) continue;
                    if (!n.IsRevealed && !n.IsFlagged) n.OnLeftClick();
                }
            }
        }
        else
        {
            StartCoroutine(FloodReveal(this));
        } 
    }

    protected virtual void ToggleFlag()
    {
        if (IsRevealed) return;
        IsFlagged = !IsFlagged;
        SoundManager.instance.PlaySound(flagSound, transform.position, Settings.sfxVolume);
        RefreshVisual();
    }

    // Reveals ring by ring, waiting RevealDelay between each ring for the animation.
    // Spawns missing tiles as it goes, since the map is infinite.
    protected static IEnumerator FloodReveal(Tile start)
    {
        List<Tile> frontier = new List<Tile> { start };
        HashSet<Vector2Int> queued = new HashSet<Vector2Int> { start.GridPos };

        int counter = 0;//counter for the number of tiles revealed in this flood

        while (frontier.Count > 0)
        {
            List<Tile> next = new List<Tile>();

            foreach (Tile t in frontier)
            {
                if (t == null) continue;
                t.RevealSelf(false, counter % 2 != 1);

                counter++;

                if (t.AdjacentBombs != 0) continue; // numbers stop the spread

                foreach (Vector2Int o in Neighbours)
                {
                    Vector2Int p = t.GridPos + o;
                    if (queued.Contains(p) || queued.Count >= MaxFloodTiles) continue;

                    Tile n = GetOrCreate(p);
                    if (n == null || n.IsRevealed || n.IsFlagged || n.IsBomb) continue;

                    queued.Add(p);
                    next.Add(n);
                }
            }

            frontier = next;
            if (frontier.Count > 0) yield return new WaitForSeconds(RevealDelay);
        }
        Gamemanager.instance.AddAreaRevealed(counter);
    }

    public virtual void RevealSelf(bool countForProgress = true, bool playSound = true)
    {
        if (IsRevealed) return;

        if (playSound) SoundManager.instance.PlaySound(revealSound, transform.position, Settings.sfxVolume);
        IsRevealed = true;
        IsFlagged = false;
        AdjacentBombs = CountAdjacentBombs();
        RefreshVisual();

        if (countForProgress) Gamemanager.instance.AddAreaRevealed(1);
    }

    protected virtual int CountAdjacentBombs()
    {
        int count = 0;
        foreach (Vector2Int o in Neighbours)
            if (IsBombAt(GridPos + o)) count++;
        return count;
    }
    protected virtual int CountAdjacentFlags()
    {
        int count = 0;
        foreach (Vector2Int o in Neighbours)
            if (IsFlaggedAt(GridPos + o)) count++;
        return count;
    }
    protected virtual void UpdateTag()
    {
        tag = IsBombAt(GridPos) ? "Bomb" : "NotBomb";
    }

    // ================= Visuals =================

    protected virtual void RefreshVisual()
    {
        Sprite s;

        if (!IsRevealed) s = IsFlagged ? flagSprite : hiddenSprite;
        else if (IsBomb) s = bombSprite;
        else s = numberSprites[AdjacentBombs];

        if (s == null)
        {
            Debug.LogWarning($"Tile at {GridPos} is missing a sprite for this state", this);
            return;
        }

        sr.sprite = s;
    }
}