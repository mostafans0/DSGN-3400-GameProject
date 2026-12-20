using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Level3RockManager : MonoBehaviour
{
    [System.Serializable]
    public class RockPair
    {
        public Rigidbody2D rock;
        public Transform target;
        [HideInInspector] public bool placed;
    }

    [Header("Rock Task")]
    public RockPair[] pairs = new RockPair[3];
    public float snapDistance = 0.5f;

    [Header("Player Transformation")]
    public SpriteRenderer playerRenderer;
    public Sprite humanSprite;

    [Header("Body Artifact Cutscene")]
    public bool hasBodyArtifact = false;
    public GameObject artifactOverlay;
    public CanvasGroup overlayCanvasGroup;
    public RectTransform artifactImageTransform;
    public TextMeshProUGUI artifactTitleText;
    public RectTransform artifactGlowTransform;
    public AudioSource sfxSource;
    public AudioClip artifactSfxClip;
    public GameObject gameplayHud;    // Drag your UIDocument here to hide HUD during cutscene
    public float completionPause = 1.5f;
    public float fadeInDuration = 1.5f;
    public float holdDuration = 6.0f;
    public float fadeOutDuration = 1.5f;

    public bool IsSolved { get; private set; }

    void Start()
    {
        if (artifactOverlay != null)
            artifactOverlay.SetActive(false);
    }

    void FixedUpdate()
    {
        if (IsSolved)
            return;

        int placedCount = 0;

        foreach (RockPair pair in pairs)
        {
            if (pair == null || pair.rock == null || pair.target == null)
                continue;

            if (!pair.placed && Vector2.Distance(
                pair.rock.position,
                pair.target.position) <= snapDistance)
            {
                pair.rock.position = pair.target.position;
                pair.rock.bodyType = RigidbodyType2D.Static;
                pair.placed = true;
            }

            if (pair.placed)
                placedCount++;
        }

        if (pairs.Length > 0 && placedCount == pairs.Length)
            CompleteTask();
    }

    void CompleteTask()
    {
        if (hasBodyArtifact) return;
        IsSolved = true;
        hasBodyArtifact = true;

        // Disable player movement
        if (playerRenderer != null)
        {
            PlayerController player =
                playerRenderer.GetComponentInParent<PlayerController>();

            if (player != null)
                player.enabled = false;
        }

        StartCoroutine(ArtifactCutsceneRoutine());
    }

    IEnumerator ArtifactCutsceneRoutine()
    {
        // 1. Brief pause so the player sees the final rock snap & transform into human
        yield return new WaitForSecondsRealtime(completionPause);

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

        // Preserve whatever Scale you set on ArtifactImage and ArtifactGlow in the Inspector
        Vector3 artifactBaseScale = artifactImageTransform != null ? artifactImageTransform.localScale : Vector3.one;
        Vector3 glowBaseScale = artifactGlowTransform != null ? artifactGlowTransform.localScale : Vector3.one;

        Vector3 artifactStartScale = artifactBaseScale * 0.6f;
        Vector3 glowStartScale = glowBaseScale * 0.6f;

        if (artifactImageTransform != null)
            artifactImageTransform.localScale = artifactStartScale;

        if (artifactGlowTransform != null)
            artifactGlowTransform.localScale = glowStartScale;

        // 2. Fade in dark overlay + scale up Body Artifact & Glow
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

            yield return null;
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

        // 4. Fade artifact, glow & text out to solid black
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

        // 5. Re-enable UIDocument so the existing Game Complete panel is visible
        if (gameplayHud != null)
            gameplayHud.SetActive(true);

        if (UIHandler.instance != null)
            UIHandler.instance.ShowGameComplete();

        // Freeze gameplay
        Time.timeScale = 0f;
    }

    void OnDestroy()
    {
        if (IsSolved)
            Time.timeScale = 1f;
    }
}