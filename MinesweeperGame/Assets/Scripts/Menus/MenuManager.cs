using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
enum InputMode
{
    Flag,
    Reveal,
    moveleft,
    moveright,
    moveup,
    movedown
}

public class MenuManager : MonoBehaviour
{
    [Header("-- In Menu --")]
    [SerializeField] GameObject mainMenu;
    [SerializeField] GameObject settingsMenu;
    [Header("")]
    [SerializeField] GameObject FlagInputButton;
    [SerializeField] GameObject RevealInputButton;
    [SerializeField] GameObject MoveLeftInputButton;
    [SerializeField] GameObject MoveRightInputButton;
    [SerializeField] GameObject MoveUpInputButton;
    [SerializeField] GameObject MoveDownInputButton;
    [Header("")]
    [SerializeField] private InputActionAsset inputActions;

    [Header("")]
    [Header("-- Playing --")]
    [SerializeField] GameObject pauseMenu;


    InputAction FlagAction;
    InputAction RevealAction;
    InputAction MoveLeftAction;
    InputAction MoveRightAction;
    InputAction MoveUpAction;
    InputAction MoveDownAction;
    InputAction pauseAction;
    private void Awake()
    {
        var gameplayMap = inputActions.FindActionMap("Player", throwIfNotFound: true);
        FlagAction = gameplayMap.FindAction("Flag", throwIfNotFound: true);
        RevealAction = gameplayMap.FindAction("Reveal", throwIfNotFound: true);
        MoveLeftAction = gameplayMap.FindAction("MoveLeft", throwIfNotFound: true);
        MoveRightAction = gameplayMap.FindAction("MoveRight", throwIfNotFound: true);
        MoveUpAction = gameplayMap.FindAction("MoveUp", throwIfNotFound: true);
        MoveDownAction = gameplayMap.FindAction("MoveDown", throwIfNotFound: true);
        pauseAction = gameplayMap.FindAction("Pause", throwIfNotFound: true);
    }
    private void Update()
    {
        if(pauseAction.triggered)
        {
            EventSystem.current.SetSelectedGameObject(pauseMenu.transform.GetComponentInChildren<Button>().gameObject);
            pauseMenu.SetActive(!pauseMenu.activeSelf);
            Time.timeScale = pauseMenu.activeSelf ? 0f : 1f;
        }
    }
    public void ResumeButton()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
    }
    public void PlayGameButton()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
    }
    public void MainMenuButton()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
    public void QuitGameButton()
    {
        Application.Quit();
    }
    public void SettingsMenuButton()
    {
        mainMenu.SetActive(false);
        settingsMenu.SetActive(true);

        EventSystem.current.SetSelectedGameObject(settingsMenu.transform.GetComponentInChildren<Button>().gameObject);
    }
    public void BackButton()
    {
        mainMenu.SetActive(true);
        settingsMenu.SetActive(false);

        EventSystem.current.SetSelectedGameObject(mainMenu.transform.GetComponentInChildren<Button>().gameObject);
    }

    public void SetInputModeForFlag()
    {
        FlagInputButton.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "Flag: ???";
        StartCoroutine(WaitForInput(InputMode.Flag));
    }

    public void SetInputModeForReveal()
    {
        RevealInputButton.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "Reveal: ???";
        StartCoroutine(WaitForInput(InputMode.Reveal));
    }
    public void SetInputModeForMoveRight()
    {
        MoveRightInputButton.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "Move Right: ???";
        StartCoroutine(WaitForInput(InputMode.moveright));
    }

    public void SetInputModeForMoveLeft()
    {
        MoveLeftInputButton.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "Move Left: ???";
        StartCoroutine(WaitForInput(InputMode.moveleft));
    }

    public void SetInputModeForMoveUp()
    {
        MoveUpInputButton.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "Move Up: ???";
        StartCoroutine(WaitForInput(InputMode.moveup));
    }

    public void SetInputModeForMoveDown()
    {
        MoveDownInputButton.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "Move Down: ???";
        StartCoroutine(WaitForInput(InputMode.movedown));
    }

    public void ResetInputBindings()
    {
        ResetFlagBinding();
        ResetRevealBinding();
        ResetMoveLeftBinding();
        ResetMoveRightBinding();
        ResetMoveUpBinding();
        ResetMoveDownBinding();
    }
    public void ResetFlagBinding()
    {
        FlagAction.RemoveBindingOverride(0);
    }
    public void ResetRevealBinding()
    {
        RevealAction.RemoveBindingOverride(0);
    }
    public void ResetMoveLeftBinding()
    {
        MoveLeftAction.RemoveBindingOverride(0);
    }
    public void ResetMoveRightBinding()
    {
        MoveRightAction.RemoveBindingOverride(0);
    }
    public void ResetMoveUpBinding()
    {
        MoveUpAction.RemoveBindingOverride(0);
    }
    public void ResetMoveDownBinding()
    {
        MoveDownAction.RemoveBindingOverride(0);
    }

    IEnumerator WaitForInput(InputMode inputMode)
    {
        bool inputReceived = false;

        while(!inputReceived)
        {
            if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
            {
                foreach (var key in Keyboard.current.allKeys)
                {
                    if (key.wasPressedThisFrame)
                    {
                        switch (inputMode)
                        {
                            case InputMode.Flag:
                                FlagInputButton.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "Flag: " + key.displayName;
                                FlagAction.ApplyBindingOverride(0, key.path);
                                break;
                            case InputMode.Reveal:
                                RevealInputButton.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "Reveal: " + key.displayName;
                                RevealAction.ApplyBindingOverride(0, key.path);
                                break;
                            case InputMode.moveleft:
                                MoveLeftInputButton.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "Move Left: " + key.displayName;
                                MoveLeftAction.ApplyBindingOverride(0, key.path);
                                break;
                            case InputMode.moveright:
                                MoveRightInputButton.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "Move Right: " + key.displayName;
                                MoveRightAction.ApplyBindingOverride(0, key.path);
                                break;
                            case InputMode.moveup:
                                MoveUpInputButton.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "Move Up: " + key.displayName;
                                MoveUpAction.ApplyBindingOverride(0, key.path);
                                break;
                            case InputMode.movedown:
                                MoveDownInputButton.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "Move Down: " + key.displayName;
                                MoveDownAction.ApplyBindingOverride(0, key.path);
                                break;
                        }
                        yield break; // Exit the coroutine once a key is found
                    }
                }
            }
            yield return null;

        }
    }

}
