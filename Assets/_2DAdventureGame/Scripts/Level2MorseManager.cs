using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Level2MorseManager : MonoBehaviour
{
    public AudioSource backgroundMusic;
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
    [Header("Book Sound")]
    public AudioSource bookAudioSource;
    public AudioClip pageFlipSound;

    [Header("Morse settings")]
    [Min(0.05f)] public float dashThreshold = 0.35f;
    public UnityEvent onMorseCompleted = new UnityEvent();

    [Header("Level Win & Soul Artifact Cutscene")]
    public string nextScene = "Level 3";
    public bool hasSoulArtifact = false;
    public GameObject artifactOverlay;
    public CanvasGroup overlayCanvasGroup;
    public RectTransform artifactImageTransform;
    public TextMeshProUGUI artifactTitleText;
    public RectTransform artifactGlowTransform;
    public AudioSource sfxSource;
    public AudioClip artifactSfxClip; // Optional chime / whisper SFX
    public GameObject gameplayHud;    // Drag your UIDocument here to hide the HUD
    public float completionPause = 2.0f;
    public float fadeInDuration = 1.0f;
    public float holdDuration = 2.5f;
    public float fadeOutDuration = 0.8f;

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
        if (hasSoulArtifact) return;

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

        // Only allow page turning when the book is open
        if (mode == Mode.Book && (prevPage || nextPage))
        {
            int previousPage = page;

            if (prevPage)
                page = Mathf.Max(0, page - 1);
            else
                page = Mathf.Min(Pages.Length - 1, page + 1);

            // Play sound when the page changes
            if (page != previousPage &&
                bookAudioSource != null &&
                pageFlipSound != null)
            {
                bookAudioSource.PlayOneShot(pageFlipSound);
            }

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

        if (hasSoulArtifact) return;

        if (!nearBook && mode == Mode.Book)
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
            CollectSoulArtifact();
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
            ? "X/△: •/—  Confirm: A/X  Delete: Backspace  Close: B/O"
            : "R: •/—  Confirm: Enter  Delete: Backspace";

        string status = string.IsNullOrEmpty(feedback) ? "" : feedback;

        Show("Wandering Soul",
            progress + "   (" + TargetPhrase + ")" + " " +
            "Letter " + (letterIndex + 1) + "/" + TargetLetters.Length + " (" + TargetLetters[letterIndex] + ")   \n\nInput: " + (input.Length == 0 ? "_" : input) + "\n\n" + status +
            "\n" + controls);
    }

    void OpenBook()
    {
        HidePrompts();
        mode = Mode.Book;
        recording = false;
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
        HideBook();
        recording = false;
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

    public void CollectSoulArtifact()
    {
        if (hasSoulArtifact) return;
        hasSoulArtifact = true;

        HideBook();
        HidePrompts();
        StartCoroutine(ArtifactCutsceneRoutine());
    }

    IEnumerator ArtifactCutsceneRoutine()
    {
        // 1. Brief pause so the player can read the soul's thank-you line
        yield return new WaitForSecondsRealtime(completionPause);

        if (textBoxPanel != null)
            textBoxPanel.SetActive(false);

        if (gameplayHud != null)
            gameplayHud.SetActive(false);

        if (artifactOverlay != null)
            artifactOverlay.SetActive(true);

        if (overlayCanvasGroup != null)
            overlayCanvasGroup.alpha = 0f;

        if (artifactTitleText != null)
        {
            Color c = artifactTitleText.color;
            c.a = 0f;
            artifactTitleText.color = c;
        }

        if (sfxSource != null && artifactSfxClip != null)
            sfxSource.PlayOneShot(artifactSfxClip);

        // Preserve whatever Scale you set in the Inspector
        Vector3 artifactBaseScale = artifactImageTransform != null ? artifactImageTransform.localScale : Vector3.one;
        Vector3 glowBaseScale = artifactGlowTransform != null ? artifactGlowTransform.localScale : Vector3.one;

        Vector3 artifactStartScale = artifactBaseScale * 0.6f;
        Vector3 glowStartScale = glowBaseScale * 0.6f;

        if (artifactImageTransform != null)
            artifactImageTransform.localScale = artifactStartScale;

        if (artifactGlowTransform != null)
            artifactGlowTransform.localScale = glowStartScale;

        float musicStartVolume = backgroundMusic != null ? backgroundMusic.volume : 0f;

        // 2. Fade in dark overlay + scale up Soul Artifact & Glow + fade out background music
        float t = 0f;
        while (t < fadeInDuration)
        {
            t += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(t / fadeInDuration);
            float eased = 1f - Mathf.Pow(1f - progress, 3f);

            if (overlayCanvasGroup != null)
                overlayCanvasGroup.alpha = eased;

            if (artifactImageTransform != null)
                artifactImageTransform.localScale = Vector3.Lerp(artifactStartScale, artifactBaseScale, eased);

            if (artifactGlowTransform != null)
                artifactGlowTransform.localScale = Vector3.Lerp(glowStartScale, glowBaseScale, eased);

            if (artifactTitleText != null)
            {
                Color c = artifactTitleText.color;
                c.a = eased;
                artifactTitleText.color = c;
            }

            if (backgroundMusic != null)
                backgroundMusic.volume = Mathf.Lerp(musicStartVolume, 0f, progress);

            yield return null;
        }

        // Pause cleanly once volume hits 0
        if (backgroundMusic != null)
        {
            backgroundMusic.volume = 0f;
            backgroundMusic.Pause();
        }

        // 3. Hold with a slow breathing pulse around your base scales
        float holdTimer = 0f;
        while (holdTimer < holdDuration)
        {
            holdTimer += Time.unscaledDeltaTime;
            float wave = Mathf.Sin(holdTimer * 3f);

            if (artifactImageTransform != null)
                artifactImageTransform.localScale = artifactBaseScale * (1f + wave * 0.05f);

            if (artifactGlowTransform != null)
                artifactGlowTransform.localScale = glowBaseScale * (1f + wave * 0.12f);

            yield return null;
        }

        // 4. Fade artifact, glow & text out to solid black before loading Level 3
        t = 0f;
        Image artifactImg = artifactImageTransform != null
            ? artifactImageTransform.GetComponent<Image>()
            : null;

        Image glowImg = artifactGlowTransform != null
            ? artifactGlowTransform.GetComponent<Image>()
            : null;

        while (t < fadeOutDuration)
        {
            t += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(t / fadeOutDuration);
            float alpha = 1f - progress;

            if (artifactImg != null)
            {
                Color c = artifactImg.color;
                c.a = alpha;
                artifactImg.color = c;
            }

            if (glowImg != null)
            {
                Color c = glowImg.color;
                c.a = alpha;
                glowImg.color = c;
            }

            if (artifactTitleText != null)
            {
                Color c = artifactTitleText.color;
                c.a = alpha;
                artifactTitleText.color = c;
            }

            yield return null;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(nextScene);
    }
}