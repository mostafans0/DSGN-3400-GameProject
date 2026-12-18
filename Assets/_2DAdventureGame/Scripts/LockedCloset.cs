using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class LockedCloset : MonoBehaviour
{
    [Header("Keypad UI")]
    public GameObject keypadPanel;
    public TMP_InputField codeInputField;
    public TextMeshProUGUI feedbackText;

    bool playerInRange = false;
    bool isUnlocked = false;

    void Start()
    {
        if (keypadPanel != null)
            keypadPanel.SetActive(false);
    }

    void Update()
    {
        if (!playerInRange || isUnlocked) return;

        bool interactPressed =
            (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) ||
            (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame);

        if (interactPressed && keypadPanel != null && !keypadPanel.activeSelf)
        {
            OpenKeypad();
        }
    }

    void OpenKeypad()
    {
        if (Level1PuzzleManager.instance != null)
            Level1PuzzleManager.instance.HideMessage();

        keypadPanel.SetActive(true);
        if (codeInputField != null)
        {
            codeInputField.text = "";
            codeInputField.ActivateInputField();
        }
        if (feedbackText != null)
            feedbackText.text = "Enter the 6-digit code in order (Tables 1 → 2 → 3).";
    }

    public void CloseKeypad()
    {
        if (keypadPanel != null)
            keypadPanel.SetActive(false);

        if (playerInRange && !isUnlocked && Level1PuzzleManager.instance != null)
            Level1PuzzleManager.instance.ShowMessage("Locked Closet", "Press [E] to enter the 6-digit code.");
    }

    // Hook this up to your "Submit" button's OnClick() event
    public void SubmitCode()
    {
        if (Level1PuzzleManager.instance == null || codeInputField == null) return;

        string entered = codeInputField.text.Trim();

        if (Level1PuzzleManager.instance.CheckCode(entered))
        {
            isUnlocked = true;
            CloseKeypad();
            Level1PuzzleManager.instance.CollectMindArtifact();
        }
        else
        {
            if (feedbackText != null)
                feedbackText.text = "Wrong code! Check the order of Tables 1, 2, and 3.";
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isUnlocked) return;

        if (other.GetComponent<PlayerController>() != null)
        {
            playerInRange = true;
            if (Level1PuzzleManager.instance != null)
                Level1PuzzleManager.instance.ShowMessage("Locked Closet", "Press [E] to enter the 6-digit code.");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() != null)
        {
            playerInRange = false;
            CloseKeypad();
            if (Level1PuzzleManager.instance != null)
                Level1PuzzleManager.instance.HideMessage();
        }
    }
}