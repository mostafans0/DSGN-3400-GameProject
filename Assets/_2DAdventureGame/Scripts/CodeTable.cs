using UnityEngine;
using UnityEngine.InputSystem;

public class CodeTable : MonoBehaviour
{
    [Range(0, 2)]
    public int tableIndex = 0;

    [Header("Floating Interact Prompt")]
    public SpriteRenderer promptRenderer;
    public Sprite keyboardPromptSprite;   // Drag your "Press E" sprite here
    public Sprite controllerPromptSprite; // Drag your "Press Y / Triangle" sprite here

    bool playerInRange = false;
    bool showingClue = false;
    static bool usingGamepad = false;

    void Start()
    {
        if (promptRenderer != null)
            promptRenderer.enabled = false;
    }

    void Update()
    {
        DetectLastInputDevice();

        if (!playerInRange) return;

        if (promptRenderer != null && !showingClue)
            promptRenderer.sprite = usingGamepad ? controllerPromptSprite : keyboardPromptSprite;

        bool interactPressed =
            (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) ||
            (Gamepad.current != null && Gamepad.current.buttonNorth.wasPressedThisFrame); // Y / Triangle

        if (interactPressed && Level1PuzzleManager.instance != null)
        {
            showingClue = !showingClue;

            if (showingClue)
            {
                if (promptRenderer != null) promptRenderer.enabled = false;
                Level1PuzzleManager.instance.ShowClueImage(tableIndex);
            }
            else
            {
                Level1PuzzleManager.instance.HideClueImage();
                if (promptRenderer != null) promptRenderer.enabled = true;
            }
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

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() != null)
        {
            playerInRange = true;
            showingClue = false;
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
            showingClue = false;
            if (promptRenderer != null) promptRenderer.enabled = false;
            if (Level1PuzzleManager.instance != null)
                Level1PuzzleManager.instance.HideClueImage();
        }
    }
}