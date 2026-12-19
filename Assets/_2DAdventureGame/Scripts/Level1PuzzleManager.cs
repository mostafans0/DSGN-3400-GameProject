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
        StartCoroutine(WinLevelRoutine());
    }

    IEnumerator WinLevelRoutine()
    {
        HideClueImage();
        ShowMessage("Mind Artifact", "You unlocked the closet and claimed the Mind Artifact!");

        if (UIHandler.instance != null)
            UIHandler.instance.ShowWinMessage();

        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(3f);
        Time.timeScale = 1f;

        if (!string.IsNullOrEmpty(nextScene))
            SceneManager.LoadScene(nextScene);
    }
}