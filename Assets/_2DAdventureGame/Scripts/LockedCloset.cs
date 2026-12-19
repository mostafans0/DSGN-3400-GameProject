using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using TMPro;

public class LockedCloset : MonoBehaviour
{
    [Header("Closet Sprite")]
    public SpriteRenderer closetRenderer;
    public Sprite openClosetSprite;

    [Header("Keypad UI")]
    public GameObject keypadPanel;
    public TMP_InputField codeInputField;
    public TextMeshProUGUI feedbackText;
    public GameObject defaultSelectedButton; // Drag SubmitButton here

    [Header("Floating Interact Prompt")]
    public SpriteRenderer promptRenderer;
    public Sprite keyboardPromptSprite;   // Drag your "Press E" sprite here
    public Sprite controllerPromptSprite; // Drag your "Press Y / Triangle" sprite here

    bool playerInRange = false;
    bool isUnlocked = false;
    bool usingGamepad = false;

    void Start()
    {
        if (keypadPanel != null) keypadPanel.SetActive(false);
        if (promptRenderer != null) promptRenderer.enabled = false;
    }

    void Update()
    {
        DetectLastInputDevice();

        if (!playerInRange || isUnlocked) return;

        bool keypadOpen = keypadPanel != null && keypadPanel.activeSelf;

        if (!keypadOpen && promptRenderer != null)
            promptRenderer.sprite = usingGamepad ? controllerPromptSprite : keyboardPromptSprite;

        bool interactPressed =
            (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) ||
            (Gamepad.current != null && Gamepad.current.buttonNorth.wasPressedThisFrame); // Y / Triangle

        bool cancelPressed =
            (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) ||
            (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame);  // B / Circle

        if (!keypadOpen && interactPressed)
        {
            OpenKeypad();
        }
        else if (keypadOpen && cancelPressed)
        {
            CloseKeypad();
        }
    }

    void DetectLastInputDevice()
    {
        if (Gamepad.current != null &&
            (Gamepad.current.leftStick.ReadValue().sqrMagnitude > 0.05f ||
             Gamepad.current.dpad.ReadValue().sqrMagnitude > 0.05f ||
             Gamepad.current.buttonNorth.wasPressedThisFrame ||
             Gamepad.current.buttonSouth.wasPressedThisFrame))
        {
            usingGamepad = true;
        }
        else if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
        {
            usingGamepad = false;
        }
    }

    void OpenKeypad()
    {
        if (promptRenderer != null) promptRenderer.enabled = false;
        if (Level1PuzzleManager.instance != null)
            Level1PuzzleManager.instance.HideMessage();

        keypadPanel.SetActive(true);

        if (codeInputField != null)
        {
            codeInputField.text = "";
            if (!usingGamepad)
                codeInputField.ActivateInputField();
        }

        if (usingGamepad && defaultSelectedButton != null && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(defaultSelectedButton);
        }

        if (feedbackText != null)
            feedbackText.text = "Enter the 6-digit code in order (Tables 1 → 2 → 3).";
    }

    public void CloseKeypad()
    {
        if (keypadPanel != null)
            keypadPanel.SetActive(false);

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);

        if (playerInRange && !isUnlocked && promptRenderer != null)
            promptRenderer.enabled = true;
    }

    public void SubmitCode()
    {
        if (codeInputField == null || Level1PuzzleManager.instance == null) return;

        if (Level1PuzzleManager.instance.CheckCode(codeInputField.text.Trim()))
        {
            isUnlocked = true;
            if (closetRenderer != null && openClosetSprite != null)
                closetRenderer.sprite = openClosetSprite;
            if (promptRenderer != null) promptRenderer.enabled = false;
            keypadPanel.SetActive(false);
            Level1PuzzleManager.instance.CollectMindArtifact();
        }
        else
        {
            if (feedbackText != null)
                feedbackText.text = "Wrong code. Check Tables 1, 2, and 3.";
            codeInputField.text = "";
            if (!usingGamepad)
                codeInputField.ActivateInputField();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() != null && !isUnlocked)
        {
            playerInRange = true;
            if (promptRenderer != null)
            {
                promptRenderer.sprite = usingGamepad ? controllerPromptSprite : keyboardPromptSprite;
                promptRenderer.enabled = true;
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() != null)
        {
            playerInRange = false;
            if (promptRenderer != null) promptRenderer.enabled = false;
            if (keypadPanel != null && keypadPanel.activeSelf)
                keypadPanel.SetActive(false);
        }
    }
}