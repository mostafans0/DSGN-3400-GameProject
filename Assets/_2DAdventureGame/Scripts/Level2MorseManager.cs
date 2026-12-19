using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

public class Level2MorseManager : MonoBehaviour
{
    [Header("Dialogue UI")]
    public GameObject textBoxPanel;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI bodyText;

    [Header("Book UI")]
    public Image bookPageImage;
    public Sprite[] bookPageSprites = new Sprite[3];

    [Header("Morse settings")]
    [Min(0.05f)] public float dashThreshold = 0.35f;
    public UnityEvent onMorseCompleted = new UnityEvent();

    public bool HasBook { get; private set; }
    public bool IsSolved { get; private set; }

    // Choose one word when Level 2 loads and keep it for the whole task.
    private static readonly string[] Words = { "ZEN", "JOY", "LUV" };
    private static readonly string[][] WordCodes =
    {
        new string[] { "--..", ".", "-." },
        new string[] { ".---", "---", "-.--" },
        new string[] { ".-..", "..-", "...-" }
    };

    private string targetWord;
    private string[] targetCodes;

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

    void Awake()
    {
        int choice = Random.Range(0, Words.Length);
        targetWord = Words[choice];
        targetCodes = WordCodes[choice];
    }

       void Start()
    {
        HideBook();
        RefreshPrompt();
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            CloseView();
            return;
        }

        if (HasBook && (keyboard.oKey.wasPressedThisFrame ||
                        keyboard.pKey.wasPressedThisFrame))
        {
            if (mode != Mode.Book)
            {
                OpenBook();
            }
            else if (keyboard.oKey.wasPressedThisFrame)
                page = Mathf.Max(0, page - 1);
                else
                page = Mathf.Min(Pages.Length - 1, page + 1);

            ShowBook();
            return;
        }

        if (keyboard.eKey.wasPressedThisFrame)
        {
            if (mode == Mode.Book || mode == Mode.Soul || mode == Mode.Complete)
            {
                CloseView();
            }
            else if (nearSoul)
            {
                if (IsSolved)
                    Show("Wandering Soul", targetWord + ". Thank you!");
                else if (!HasBook)
                    Show("Wandering Soul", "Find the Morse book and teach me how to speak to humans.");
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

        if (keyboard.rKey.wasPressedThisFrame)
        {
            pressedAt = Time.unscaledTime;
            recording = true;
        }

        if (keyboard.rKey.wasReleasedThisFrame && recording)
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

        if (keyboard.backspaceKey.wasPressedThisFrame && input.Length > 0)
        {
            input = input.Substring(0, input.Length - 1);
            feedback = "";
            ShowSoul();
        }

        if (keyboard.enterKey.wasPressedThisFrame && !recording)
            SubmitLetter();
    }

public void SetPlayerNear(MorseInteraction.ObjectType type, bool isNear)
    {
        if (type == MorseInteraction.ObjectType.Book) nearBook = isNear;
        else nearSoul = isNear;

        if (!nearSoul && (mode == Mode.Soul || mode == Mode.Complete))
        {
            recording = false;
            input = "";
            mode = Mode.Idle;
        }

        if (!nearSoul && mode == Mode.Book && resumeSoulAfterBook)
        {
            resumeSoulAfterBook = false;
            input = "";
        }

        if (mode == Mode.Idle) RefreshPrompt();
    }

    void SubmitLetter()
    {
        if (input.Length == 0) return;

        if (input != targetCodes[letterIndex])
        {
            input = "";
            feedback = "Blrr... grr? That did not sound right. Try again.";
            ShowSoul();
            return;
        }

                letterIndex++;
        input = "";

        if (letterIndex == targetWord.Length)
        {
            IsSolved = true;
            mode = Mode.Complete;
            Show("Wandering Soul", targetWord + "! I can finally speak. Thank you!\nMorse task complete.");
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
        for (int i = 0; i < targetWord.Length; i++)
            progress += (i < letterIndex ? targetWord[i].ToString() : "_") + " ";

        Show("Wandering Soul",
            "Teach me: " + targetWord + "\n" + progress + "\nLetter " + (letterIndex + 1) + " of " + targetWord.Length +
            "\nInput: " + (input.Length == 0 ? "_" : input) +
            "\nR: tap/hold   Enter: check   Backspace: delete   O/P: book\n" + feedback);
    }

    void OpenBook()
    {
        resumeSoulAfterBook = mode == Mode.Soul && nearSoul && !IsSolved;
        mode = Mode.Book;
        recording = false;
        // Keep the last page and unfinished Morse letter.
    }

      void ShowBook()
    {
        if (bookPageImage != null && bookPageSprites != null &&
            page < bookPageSprites.Length && bookPageSprites[page] != null)
        {
            if (textBoxPanel != null) textBoxPanel.SetActive(false);

            bookPageImage.sprite = bookPageSprites[page];
            bookPageImage.preserveAspect = true;
            bookPageImage.gameObject.SetActive(true);
        }
        else
        {
            // Text fallback if the images have not been assigned.
            HideBook();
            Show("Morse Book", Pages[page] +
                "\nPage " + (page + 1) + "/" + Pages.Length +
                "\n[O] Previous   [P] Next   [E/Esc] Close");
        }
    }

    void HideBook()
    {
        if (bookPageImage != null)
            bookPageImage.gameObject.SetActive(false);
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
        if (nearSoul)
            Show("Wandering Soul", IsSolved ? targetWord + ". Thank you!" : "Press [E] to talk to the soul.");
        else if (nearBook)
            Show("Morse Book", HasBook ? "Press [E] to read the book." : "Press [E] to pick up and read the book.");
        else if (textBoxPanel != null)
            textBoxPanel.SetActive(false);
    }

   void Show(string title, string message)
    {
        if (textBoxPanel != null) textBoxPanel.SetActive(true);
        if (titleText != null) titleText.text = title;
        if (bodyText != null) bodyText.text = message;
    }
}
