using UnityEngine;

public class WorldMaker : MonoBehaviour
{
    [SerializeField] GameObject playerCam;
    [SerializeField] GameObject tilePrefab;
    private Camera cam;
    Vector3 lastCamPos;

    private void FixedUpdate()
    {

        if (Vector3.Distance(lastCamPos, playerCam.transform.position) > 0.1f)
        {
            Vector3 moveDir = (playerCam.transform.position - lastCamPos).normalized;
            Vector3 edgePosition = GetLeadingEdge(moveDir);

            CreateArea(edgePosition);
            lastCamPos = playerCam.transform.position;
        }

    }
    void CreateArea(Vector3 edgePosition) //edgePosition is the position of the leading edge of the camera's viewport, but also used as the position where we want to create a new tile if there isn't one already
    {
        RaycastHit2D hit = Physics2D.Raycast(edgePosition, Vector2.zero, 0f);

        if(hit.collider == null)
        {
            Instantiate(tilePrefab, edgePosition, Quaternion.identity);
            while(true)
            {
                foreach (Vector3 dir in new Vector3[] { Vector3.up, Vector3.down, Vector3.left, Vector3.right })
                {
                    Vector3 neighborPos = edgePosition + dir;
                    if (Vector3.Distance(neighborPos, playerCam.transform.position) > 10f) return;

                    RaycastHit2D neighborHit = Physics2D.Raycast(neighborPos, Vector2.zero, 0f);
                    if (neighborHit.collider == null)
                    {
                        CreateArea(neighborPos);
                    }
                }
            }
        }
    }

    private Vector3 GetLeadingEdge(Vector3 moveDir)
    {
        // Map movement direction (-1 to 1) to viewport coordinates (0 to 1)
        // Center is 0.5f; moving right (+X) pushes viewport X toward 1.0f
        float viewportX = Mathf.Clamp01(0.5f + Mathf.Sign(moveDir.x) * 0.5f);
        float viewportY = Mathf.Clamp01(0.5f + Mathf.Sign(moveDir.y) * 0.5f);

        // If movement on an axis is nearly zero, keep it centered at 0.5f
        if (Mathf.Abs(moveDir.x) < 0.1f) viewportX = 0.5f;
        if (Mathf.Abs(moveDir.y) < 0.1f) viewportY = 0.5f;

        Vector3 edgePos = cam.ViewportToWorldPoint(new Vector3(viewportX, viewportY, 0));
        
        edgePos.z = 0f; 

        return edgePos;
    }
}


