using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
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
    [SerializeField] Slider sfxSlider;
    [SerializeField] Slider bgmSlider;
    [Header("")]
    [SerializeField] Toggle cameraPanningToggle;

    [Header("")]
    [Header("")]
    [SerializeField] Animator mainMenuAnimator;

    [Header("")]
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private GameObject inputBlocker;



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

        SetSettings();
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
    private void SetSettings() //used to set the settings menu sliders and toggles to the current settings values at the start of menu, (yes this is needed)
    {
        if(sfxSlider != null) sfxSlider.value = Settings.sfxVolume;
        if(bgmSlider != null) bgmSlider.value = Settings.bgmusicVolume;
           
        if(cameraPanningToggle != null) cameraPanningToggle.isOn = Settings.enableCameraPanning;
    }
    public void SetSFXVolume(float volume)
    {
        Settings.sfxVolume = volume;
    }
    public void SetBGMVolume(float volume)
    {
        Settings.bgmusicVolume = volume;
        SoundManager.instance.ChangeBackgroundMusicVolumeDuringPlay();
    }
    public void SetCameraPanning(bool enabled)
    {
        Settings.enableCameraPanning = enabled;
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
        Time.timeScale = 1f;
    }
    public void QuitGameButton()
    {
        Application.Quit();
        Time.timeScale = 1f;
    }
    public void SettingsMenuButton()
    {
        mainMenuAnimator.SetTrigger("OpenSettings");

        EventSystem.current.SetSelectedGameObject(settingsMenu.transform.GetComponentInChildren<Button>().gameObject);
    }
    public void BackButton()
    {
        mainMenuAnimator.SetTrigger("CloseSettings");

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
        string bindingPath = FlagAction.bindings[0].effectivePath;
        string displayName = bindingPath.Substring(bindingPath.LastIndexOf('/') + 1);
        FlagInputButton.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "Flag: " + displayName;
    }
    public void ResetRevealBinding()
    {
        RevealAction.RemoveBindingOverride(0);
        string bindingPath = RevealAction.bindings[0].effectivePath;
        string displayName = bindingPath.Substring(bindingPath.LastIndexOf('/') + 1);
        RevealInputButton.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "Reveal: " + displayName;
    }
    public void ResetMoveLeftBinding()
    {
        MoveLeftAction.RemoveBindingOverride(0);
        string bindingPath = MoveLeftAction.bindings[0].effectivePath;
        string displayName = bindingPath.Substring(bindingPath.LastIndexOf('/') + 1);
        MoveLeftInputButton.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "Move Left: " + displayName;
    }
    public void ResetMoveRightBinding()
    {
        MoveRightAction.RemoveBindingOverride(0);
        string bindingPath = MoveRightAction.bindings[0].effectivePath;
        string displayName = bindingPath.Substring(bindingPath.LastIndexOf('/') + 1);
        MoveRightInputButton.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "Move Right: " + displayName;
    }
    public void ResetMoveUpBinding()
    {
        MoveUpAction.RemoveBindingOverride(0);
        string bindingPath = MoveUpAction.bindings[0].effectivePath;
        string displayName = bindingPath.Substring(bindingPath.LastIndexOf('/') + 1);
        MoveUpInputButton.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "Move Up: " + displayName;
    }
    public void ResetMoveDownBinding()
    {
        MoveDownAction.RemoveBindingOverride(0);
        string bindingPath = MoveDownAction.bindings[0].effectivePath;
        string displayName = bindingPath.Substring(bindingPath.LastIndexOf('/') + 1);
        MoveDownInputButton.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "Move Down: " + displayName;
    }

    IEnumerator WaitForInput(InputMode inputMode)
    {
        inputBlocker.SetActive(true);
        inputBlocker.transform.SetAsLastSibling(); //make sure input blocker is on top of everything else, it should be in the hierarchy but just in case yk

        yield return null; // Prevent the click that started rebinding from being captured.

        while (true)
        {
            ButtonControl pressedButton = null;

            // Check keyboard
            if (Keyboard.current != null)
            {
                foreach (var key in Keyboard.current.allKeys)
                {
                    if (key.wasPressedThisFrame)
                    {
                        pressedButton = key;
                        break;
                    }
                }
            }

            // Check mouse
            if (pressedButton == null && Mouse.current != null)
            {
                Mouse mouse = Mouse.current;

                if (mouse.leftButton.wasPressedThisFrame) pressedButton = mouse.leftButton;

                else if (mouse.rightButton.wasPressedThisFrame) pressedButton = mouse.rightButton;

                else if (mouse.middleButton.wasPressedThisFrame) pressedButton = mouse.middleButton;

                else if (mouse.backButton.wasPressedThisFrame) pressedButton = mouse.backButton;

                else if (mouse.forwardButton.wasPressedThisFrame) pressedButton = mouse.forwardButton;
            }

            if (pressedButton != null)
            {
                string displayName = pressedButton.displayName;
                string path = pressedButton.path;

                switch (inputMode)
                {
                    case InputMode.Flag:
                        FlagInputButton.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "Flag: " + displayName;
                        FlagAction.ApplyBindingOverride(0, path);
                        break;

                    case InputMode.Reveal:
                        RevealInputButton.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "Reveal: " + displayName;
                        RevealAction.ApplyBindingOverride(0, path);
                        break;

                    case InputMode.moveleft:
                        MoveLeftInputButton.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "Move Left: " + displayName;
                        MoveLeftAction.ApplyBindingOverride(0, path);
                        break;

                    case InputMode.moveright:
                        MoveRightInputButton.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "Move Right: " + displayName;
                        MoveRightAction.ApplyBindingOverride(0, path);
                        break;

                    case InputMode.moveup:
                        MoveUpInputButton.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "Move Up: " + displayName;
                        MoveUpAction.ApplyBindingOverride(0, path);
                        break;

                    case InputMode.movedown:
                        MoveDownInputButton.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "Move Down: " + displayName;
                        MoveDownAction.ApplyBindingOverride(0, path);
                        break;
                }

                while (pressedButton.isPressed) //stop pressinggg pleaseeeeee (just to not press buttons with same click that confirms input)
                {
                    yield return null;
                }

                inputBlocker.SetActive(false);

                yield break;
            }

            yield return null;
        }
    }

}
