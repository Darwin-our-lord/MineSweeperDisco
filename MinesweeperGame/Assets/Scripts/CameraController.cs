using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [SerializeField] float cameraSpeed; //is set using the settings script at the start of the game
    [SerializeField] float cameraSprintSpeed; //is set using the settings script at the start of the game
    [SerializeField] float panBorderThickness;

    InputAction MoveLeftAction;
    InputAction MoveRightAction;
    InputAction MoveUpAction;
    InputAction MoveDownAction;
    InputAction SprintAction;
    InputAction ScrollAction;
    private void Awake()
    {
        MoveLeftAction = InputSystem.actions.FindAction("MoveLeft", throwIfNotFound: true);
        MoveRightAction = InputSystem.actions.FindAction("MoveRight", throwIfNotFound: true);
        MoveDownAction = InputSystem.actions.FindAction("MoveDown", throwIfNotFound: true);
        MoveUpAction = InputSystem.actions.FindAction("MoveUp", throwIfNotFound: true);
        SprintAction = InputSystem.actions.FindAction("Sprint", throwIfNotFound: true);
        ScrollAction = InputSystem.actions.FindAction("Scroll", throwIfNotFound: true);
    }

    void Update()
    {
        float hor = 0;
        float ver = 0;

        if(MoveRightAction.IsPressed()) { hor = 1; }
        if(MoveLeftAction.IsPressed())  { hor = -1;}
        if(MoveUpAction.IsPressed())    { ver = 1; }
        if(MoveDownAction.IsPressed())  { ver = -1;}

        Vector3 mouseWorldPos = new Vector3(Mouse.current.position.x.ReadValue(), Mouse.current.position.y.ReadValue(), 0);

        if (Settings.enableCameraPanning)
        {
            if (mouseWorldPos.y >= Screen.height - panBorderThickness) { ver = 1; }//top
            if (mouseWorldPos.y <= panBorderThickness) { ver = -1; }//bot
            if (mouseWorldPos.x >= Screen.width - panBorderThickness) { hor = 1; }//right
            if (mouseWorldPos.x <= panBorderThickness) { hor = -1; }//left
        }

        if (SprintAction.IsPressed()) transform.position += new Vector3(hor, ver, 0).normalized * cameraSprintSpeed * Time.deltaTime;
        else transform.position += new Vector3(hor, ver, 0).normalized * cameraSpeed * Time.deltaTime;

        Camera cam = GetComponent<Camera>();
        float scroll = ScrollAction.ReadValue<float>();

        if (scroll != 0)
        {
            Vector3 mouseWorldBefore = cam.ScreenToWorldPoint(new Vector3(Mouse.current.position.x.ReadValue(), Mouse.current.position.y.ReadValue(), -cam.transform.position.z));

            cam.orthographicSize -= scroll;
            cam.orthographicSize = Mathf.Clamp(cam.orthographicSize, 1f, 9f);

            Vector3 mouseWorldAfter = cam.ScreenToWorldPoint(new Vector3(Mouse.current.position.x.ReadValue(), Mouse.current.position.y.ReadValue(), -cam.transform.position.z));


            transform.position += mouseWorldBefore - mouseWorldAfter;
            
        }

        // Camera boundaries
        float limit = WorldMaker.instance.Radius + 10 + 0.49f;

        cam.orthographicSize = Mathf.Min(cam.orthographicSize, limit / Mathf.Max(1f, cam.aspect));

        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        Vector3 pos = transform.position;

        pos.x = Mathf.Clamp(pos.x, -limit + halfWidth, limit - halfWidth);
        pos.y = Mathf.Clamp(pos.y, -limit + halfHeight, limit - halfHeight);

        transform.position = pos;

    }
}
