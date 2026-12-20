using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class Level1PuzzleManager : MonoBehaviour
{
    public static Level1PuzzleManager instance;

    [Header("6-Digit Code")]
    public string fullCode = "614703";

    [Header("Level Win Settings")]
    public string nextScene = "Level2";
    public bool hasMindArtifact = false;

    [Header("TextBox UI")]
    public GameObject textBoxPanel;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI bodyText;

    [Header("Clue Note UI (For the 3 Table Sprites)")]
    public Image clueNoteImage;
    public Sprite[] tableClueSprites; // Size = 3 (Table 1, Table 2, Table 3)

    [Header("Audio")]
    public AudioSource sfxSource;
    public AudioClip paperTurnClip;
    public AudioSource backgroundMusic; // Drag your Level 1 BackgroundMusic object here

    [Header("Mind Artifact Cutscene")]
    public GameObject artifactOverlay;
    public CanvasGroup overlayCanvasGroup;
    public RectTransform artifactImageTransform;
    public TextMeshProUGUI artifactTitleText;
    public RectTransform artifactGlowTransform;
    public AudioClip artifactSfxClip; // Optional chime / whisper SFX
    public GameObject gameplayHud;
    public float openClosetPause = 0.5f;
    public float fadeInDuration = 1.0f;
    public float holdDuration = 2.5f;
    public float fadeOutDuration = 0.8f;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (textBoxPanel != null) textBoxPanel.SetActive(false);
        if (clueNoteImage != null) clueNoteImage.gameObject.SetActive(false);
    }

    public void ShowMessage(string title, string message)
    {
        if (textBoxPanel == null) return;
        textBoxPanel.SetActive(true);
        if (titleText != null) titleText.text = title;
        if (bodyText != null) bodyText.text = message;
    }

    public void HideMessage()
    {
        if (textBoxPanel != null)
            textBoxPanel.SetActive(false);
    }

    public void ShowClueImage(int tableIndex)
    {
        if (clueNoteImage == null || tableClueSprites == null) return;
        if (tableIndex < 0 || tableIndex >= tableClueSprites.Length) return;

        clueNoteImage.sprite = tableClueSprites[tableIndex];
        clueNoteImage.gameObject.SetActive(true);
        PlayPaperSound();
    }

    public void HideClueImage()
    {
        if (clueNoteImage == null || !clueNoteImage.gameObject.activeSelf) return;

        clueNoteImage.gameObject.SetActive(false);
        PlayPaperSound();
    }

    void PlayPaperSound()
    {
        if (sfxSource != null && paperTurnClip != null)
            sfxSource.PlayOneShot(paperTurnClip);
    }

    public bool CheckCode(string playerInput)
    {
        return playerInput == fullCode;
    }

    public void CollectMindArtifact()
    {
        if (hasMindArtifact) return;
        hasMindArtifact = true;

        HideMessage();
        HideClueImage();
        StartCoroutine(ArtifactCutsceneRoutine());
    }

    IEnumerator ArtifactCutsceneRoutine()
    {
        // 1. Brief pause so the player sees the closet swing open
        yield return new WaitForSecondsRealtime(openClosetPause);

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

        Vector3 startScale = Vector3.one * 0.6f;
        Vector3 endScale = Vector3.one;

        if (artifactImageTransform != null)
            artifactImageTransform.localScale = startScale;

        if (artifactGlowTransform != null)
            artifactGlowTransform.localScale = startScale;

        // Capture starting volume before fading out
        float musicStartVolume = backgroundMusic != null ? backgroundMusic.volume : 0f;

        // 2. Fade in dark overlay + scale up MindArtifact & Glow + fade out background music
        float t = 0f;
        while (t < fadeInDuration)
        {
            t += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(t / fadeInDuration);
            float eased = 1f - Mathf.Pow(1f - progress, 3f); // smooth ease-out

            if (overlayCanvasGroup != null)
                overlayCanvasGroup.alpha = eased;

            if (artifactImageTransform != null)
                artifactImageTransform.localScale = Vector3.Lerp(startScale, endScale, eased);

            if (artifactGlowTransform != null)
                artifactGlowTransform.localScale = Vector3.Lerp(startScale, endScale, eased);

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

        // 3. Hold with a slow breathing pulse (glow pulses slightly wider)
        float holdTimer = 0f;
        while (holdTimer < holdDuration)
        {
            holdTimer += Time.unscaledDeltaTime;
            float wave = Mathf.Sin(holdTimer * 3f);

            if (artifactImageTransform != null)
                artifactImageTransform.localScale = Vector3.one * (1f + wave * 0.05f);

            if (artifactGlowTransform != null)
                artifactGlowTransform.localScale = Vector3.one * (1f + wave * 0.12f);

            yield return null;
        }

        // 4. Fade artifact, glow & text out to solid black before loading Level 2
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