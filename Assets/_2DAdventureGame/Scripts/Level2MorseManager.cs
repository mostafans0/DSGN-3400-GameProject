using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Level2MorseManager : MonoBehaviour
{
    [Header("Dialogue UI")]
    public GameObject textBoxPanel;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI bodyText;

    [Header("World Prompts")]
    public GameObject bookPrompt;
    public GameObject soulPrompt;
    public Sprite keyboardPromptSprite;
    public Sprite gamepadPromptSprite;

    private bool usingGamepad;

    [Header("Book UI")]
    public Image bookPageImage;
    public Sprite[] bookPageSprites = new Sprite[3];
    public Sprite[] gamepadBookPageSprites = new Sprite[3];

    [Header("Morse settings")]
    [Min(0.05f)] public float dashThreshold = 0.35f;
    public UnityEvent onMorseCompleted = new UnityEvent();

    public bool HasBook { get; private set; }
    public bool IsSolved { get; private set; }

    private const string TargetPhrase = "ZEN JOY LUV";
    private const string TargetLetters = "ZENJOYLUV";

    private static readonly string[] TargetCodes =
    {
        "--..", ".", "-.",       // Z, E, N
        ".---", "---", "-.--",   // J, O, Y
        ".-..", "..-", "...-"    // L, U, V
    };

    private enum Mode { Idle, Book, Soul, Complete }
    private Mode mode;
    private bool nearBook;
    private bool nearSoul;
    private int page;
    private bool resumeSoulAfterBook;
    private int letterIndex;
    private string input = "";
    private string feedback = "";

    private bool recording;
    private float pressedAt;

    private static readonly string[] Pages =
    {
        "A .-   B -...   C -.-.   D -..   E .\nF ..-.   G --.   H ....   I ..",
        "J .---   K -.-   L .-..   M --   N -.\nO ---   P .--.   Q --.-   R .-.",
        "S ...   T -   U ..-   V ...-\nW .--   X -..-   Y -.--   Z --.."
    };

    void Start()
    {
        HideBook();
        UpdatePromptSprites();
        RefreshPrompt();
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        Gamepad gamepad = Gamepad.current;
        if (keyboard == null && gamepad == null) return;

        DetectInputDevice(keyboard, gamepad);

        bool escPressed = (keyboard != null && keyboard.escapeKey.wasPressedThisFrame) ||
                          (gamepad != null && gamepad.buttonEast.wasPressedThisFrame);

        bool prevPage = (keyboard != null && keyboard.oKey.wasPressedThisFrame) ||
                        (gamepad != null && gamepad.leftShoulder.wasPressedThisFrame);

        bool nextPage = (keyboard != null && keyboard.pKey.wasPressedThisFrame) ||
                        (gamepad != null && gamepad.rightShoulder.wasPressedThisFrame);

        bool interactPressed = (keyboard != null && keyboard.eKey.wasPressedThisFrame) ||
                               (gamepad != null && gamepad.buttonNorth.wasPressedThisFrame);

        bool morseDown = (keyboard != null && keyboard.rKey.wasPressedThisFrame) ||
                         (gamepad != null && gamepad.buttonWest.wasPressedThisFrame);

        bool morseUp = (keyboard != null && keyboard.rKey.wasReleasedThisFrame) ||
                       (gamepad != null && gamepad.buttonWest.wasReleasedThisFrame);

        bool backspacePressed = (keyboard != null && keyboard.backspaceKey.wasPressedThisFrame) ||
                                (gamepad != null && gamepad.selectButton.wasPressedThisFrame);

        bool submitPressed = (keyboard != null && keyboard.enterKey.wasPressedThisFrame) ||
                             (gamepad != null && gamepad.buttonSouth.wasPressedThisFrame);

        if (escPressed)
        {
            CloseView();
            return;
        }

        if (HasBook && (prevPage || nextPage))
        {
            if (mode != Mode.Book)
            {
                OpenBook();
            }
            else if (prevPage)
                page = Mathf.Max(0, page - 1);
            else
                page = Mathf.Min(Pages.Length - 1, page + 1);

            ShowBook();
            return;
        }

        if (interactPressed)
        {
            if (mode == Mode.Book || mode == Mode.Soul || mode == Mode.Complete)
            {
                CloseView();
            }
            else if (nearSoul)
            {
                if (IsSolved)
                    Show("Wandering Soul", TargetPhrase + ". Thank you!");
                else if (!HasBook)
                    Show("Wandering Soul", "My voice is bound to silence. Only the tongue of dots and dashes may free it.\nSeek the forgotten book hidden in these halls, and teach me the phrase: \"" + TargetPhrase + "\".");
                else
                {
                    mode = Mode.Soul;
                    feedback = "Teach me the next letter.";
                    ShowSoul();
                }
            }
            else if (nearBook)
            {
                HasBook = true;
                OpenBook();
                ShowBook();
            }
            return;
        }

        if (mode != Mode.Soul || !nearSoul || IsSolved) return;

        if (morseDown)
        {
            pressedAt = Time.unscaledTime;
            recording = true;
        }

        if (morseUp && recording)
        {
            recording = false;
            if (input.Length < 4)
            {
                input += Time.unscaledTime - pressedAt >= dashThreshold ? "-" : ".";
                feedback = "";
            }
            else feedback = "A letter can have at most 4 signals.";
            ShowSoul();
        }

        if (backspacePressed && input.Length > 0)
        {
            input = input.Substring(0, input.Length - 1);
            feedback = "";
            ShowSoul();
        }

        if (submitPressed && !recording)
            SubmitLetter();
    }

    void DetectInputDevice(Keyboard keyboard, Gamepad gamepad)
    {
        if (gamepad != null && (gamepad.leftStick.ReadValue().sqrMagnitude > 0.04f ||
                                gamepad.buttonSouth.wasPressedThisFrame ||
                                gamepad.buttonNorth.wasPressedThisFrame ||
                                gamepad.buttonEast.wasPressedThisFrame ||
                                gamepad.buttonWest.wasPressedThisFrame ||
                                gamepad.leftShoulder.wasPressedThisFrame ||
                                gamepad.rightShoulder.wasPressedThisFrame ||
                                gamepad.selectButton.wasPressedThisFrame))
        {
            if (!usingGamepad)
            {
                usingGamepad = true;
                UpdatePromptSprites();
                if (mode == Mode.Soul) ShowSoul();
                else if (mode == Mode.Book) ShowBook();
            }
        }
        else if (keyboard != null && keyboard.anyKey.wasPressedThisFrame)
        {
            if (usingGamepad)
            {
                usingGamepad = false;
                UpdatePromptSprites();
                if (mode == Mode.Soul) ShowSoul();
                else if (mode == Mode.Book) ShowBook();
            }
        }
    }

    void UpdatePromptSprites()
    {
        Sprite target = usingGamepad ? gamepadPromptSprite : keyboardPromptSprite;
        if (target == null) return;

        if (bookPrompt != null && bookPrompt.TryGetComponent(out SpriteRenderer bookSr))
            bookSr.sprite = target;

        if (soulPrompt != null && soulPrompt.TryGetComponent(out SpriteRenderer soulSr))
            soulSr.sprite = target;
    }

    public void SetPlayerNear(MorseInteraction.ObjectType type, bool isNear)
    {
        if (type == MorseInteraction.ObjectType.Book) nearBook = isNear;
        else nearSoul = isNear;

        if (!nearBook && mode == Mode.Book && !resumeSoulAfterBook)
        {
            HideBook();
            mode = Mode.Idle;
        }

        if (!nearSoul && (mode == Mode.Soul || mode == Mode.Complete))
        {
            recording = false;
            input = "";
            mode = Mode.Idle;
        }

        if (!nearSoul && mode == Mode.Book && resumeSoulAfterBook)
        {
            HideBook();
            resumeSoulAfterBook = false;
            input = "";
            mode = Mode.Idle;
        }

        if (mode == Mode.Idle) RefreshPrompt();
    }

    void SubmitLetter()
    {
        if (input.Length == 0) return;

        if (input != TargetCodes[letterIndex])
        {
            input = "";
            feedback = "Blrr... grr? That did not sound right. Try again.";
            ShowSoul();
            return;
        }

        letterIndex++;
        input = "";

        if (letterIndex == TargetLetters.Length)
        {
            IsSolved = true;
            mode = Mode.Complete;
            Show("Wandering Soul", TargetPhrase + "... My voice returns to the light.\nI can finally speak.\nAccept this Soul Artifact as my thanks.");
            onMorseCompleted.Invoke();
        }
        else
        {
            feedback = "That's right! Teach me the next letter.";
            ShowSoul();
        }
    }

    void ShowSoul()
    {
        string progress = "";
        for (int i = 0; i < TargetLetters.Length; i++)
        {
            progress += (i < letterIndex ? TargetLetters[i].ToString() : "_") + " ";
            if (i == 2 || i == 5)
                progress += "  ";
        }

        string controls = usingGamepad
            ? "X/△: •/—  A/X: Check  Backspace: Del  LB/RB: Book  B/O: Close"
            : "R: •/—  Enter: Check  Backspace: Del  O/P: Book";

        string status = string.IsNullOrEmpty(feedback) ? "" : feedback;

        Show("Wandering Soul",
            progress + "   (" + TargetPhrase + ")" + " " +
            "Letter " + (letterIndex + 1) + "/" + TargetLetters.Length + " (" + TargetLetters[letterIndex] + ")   \n\nInput: " + (input.Length == 0 ? "_" : input) + "\n\n" + status +
            "\n" + controls);
    }

    void OpenBook()
    {
        HidePrompts();
        resumeSoulAfterBook = mode == Mode.Soul && nearSoul && !IsSolved;
        mode = Mode.Book;
        recording = false;
        // Keep the last page and unfinished Morse letter.
    }

    void ShowBook()
    {
        Sprite[] activeSprites = (usingGamepad && gamepadBookPageSprites != null &&
                                  page < gamepadBookPageSprites.Length && gamepadBookPageSprites[page] != null)
            ? gamepadBookPageSprites
            : bookPageSprites;

        if (bookPageImage != null && activeSprites != null &&
            page < activeSprites.Length && activeSprites[page] != null)
        {
            HidePrompts();
            if (textBoxPanel != null) textBoxPanel.SetActive(false);

            bookPageImage.sprite = activeSprites[page];
            bookPageImage.preserveAspect = true;
            bookPageImage.gameObject.SetActive(true);
        }
        else
        {
            // Text fallback if the images have not been assigned.
            HideBook();
            Show("Morse Book", Pages[page] +
                "\nPage " + (page + 1) + "/" + Pages.Length +
                (usingGamepad
                    ? "\n[LB] Previous   [RB] Next   [B] Close"
                    : "\n[O] Previous   [P] Next   [E/Esc] Close"));
        }
    }

    void HideBook()
    {
        if (bookPageImage != null)
            bookPageImage.gameObject.SetActive(false);
    }

    void HidePrompts()
    {
        if (bookPrompt != null) bookPrompt.SetActive(false);
        if (soulPrompt != null) soulPrompt.SetActive(false);
    }

    void CloseView()
    {
        bool resume = mode == Mode.Book && resumeSoulAfterBook && nearSoul && !IsSolved;
        HideBook();
        resumeSoulAfterBook = false;
        recording = false;

        if (resume)
        {
            mode = Mode.Soul;
            ShowSoul();
            return;
        }

        mode = Mode.Idle;
        input = "";
        RefreshPrompt();
    }

    void RefreshPrompt()
    {
        if (textBoxPanel != null)
            textBoxPanel.SetActive(false);

        if (bookPrompt != null)
            bookPrompt.SetActive(nearBook && mode == Mode.Idle);

        if (soulPrompt != null)
            soulPrompt.SetActive(nearSoul && mode == Mode.Idle);
    }

    void Show(string title, string message)
    {
        HidePrompts();
        if (textBoxPanel != null) textBoxPanel.SetActive(true);
        if (titleText != null) titleText.text = title;
        if (bodyText != null) bodyText.text = message;
    }
}