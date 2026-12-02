using System.Collections;
using UnityEngine;

public class WorldMaker : MonoBehaviour
{
    [SerializeField] GameObject playerCam;
    [SerializeField] GameObject tilePrefab;

    [Header("Minesweeper")]
    [SerializeField, Range(0.1f, 0.35f)] float bombChance = 0.18f;
    [SerializeField] int seed = 0; // 0 means random seed
    [SerializeField] float revealDelay = 0.1f;

    private Camera cam;
    Vector3 lastCamPos;

    private void Awake()
    {
        int finalSeed = seed != 0 ? seed : Random.Range(1, int.MaxValue);
        Tile.ResetWorld(tilePrefab, bombChance, finalSeed);
        Tile.RevealDelay = revealDelay;
    }

    private void FixedUpdate()
    {
        if (cam == null) cam = playerCam.GetComponent<Camera>();

        if (lastCamPos == Vector3.zero)
        {
            lastCamPos = playerCam.transform.position;

            StartCoroutine(CreateArea(new Vector3(playerCam.transform.position.x, playerCam.transform.position.y, 0)));
        }

        if (Vector3.Distance(lastCamPos, playerCam.transform.position) > 0.1f)
        {
            Vector3 moveDir = (playerCam.transform.position - lastCamPos).normalized;
            Vector3 edgePosition = GetLeadingEdge(moveDir);

            StartCoroutine(CreateArea(edgePosition));

            lastCamPos = playerCam.transform.position;
        }
    }

    IEnumerator CreateArea(Vector3 edgePosition)
    {
        Vector2Int gridPos = new Vector2Int(Mathf.RoundToInt(edgePosition.x), Mathf.RoundToInt(edgePosition.y));

        // Uses Tile's registry instead of a raycast: a collider that was just spawned
        // isn't always picked up by a raycast in the same frame, which can cause duplicates.
        if (!Tile.Exists(gridPos))
        {
            Tile.GetOrCreate(gridPos);

            yield return new WaitForSeconds(0.1f);

            foreach (Vector2Int dir in new Vector2Int[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right })
            {
                Vector2Int neighborPos = gridPos + dir;

                // Measure in 2D so the camera's z (-10) doesn't shrink the radius
                if (Vector2.Distance(neighborPos, (Vector2)playerCam.transform.position) > 20f) continue;

                StartCoroutine(CreateArea(new Vector3(neighborPos.x, neighborPos.y, 0f)));
            }
        }
    }

    private Vector3 GetLeadingEdge(Vector3 moveDir)
    {
        float viewportX = Mathf.Clamp01(0.5f + Mathf.Sign(moveDir.x) * 0.5f);
        float viewportY = Mathf.Clamp01(0.5f + Mathf.Sign(moveDir.y) * 0.5f);

        if (Mathf.Abs(moveDir.x) < 0.1f) viewportX = 0.5f;
        if (Mathf.Abs(moveDir.y) < 0.1f) viewportY = 0.5f;

        Vector3 edgePos = cam.ViewportToWorldPoint(new Vector3(viewportX, viewportY, 0));
        edgePos.z = 0f;

        return edgePos;
    }
}