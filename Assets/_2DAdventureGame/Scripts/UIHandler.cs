using UnityEngine;
using UnityEngine.UIElements;


public class UIHandler : MonoBehaviour
{
    public static UIHandler instance { get; private set; }

    private Label m_WinText;
    private VisualElement m_Fearbar;
    private VisualElement m_Batterybar;
    private VisualElement m_Cellbar;
    private Label m_Level3Text;

    private float m_BatteryValue = 1f;
    private float m_CellValue = 0f;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        UIDocument uiDocument = GetComponent<UIDocument>();

        m_Fearbar = uiDocument.rootVisualElement
            .Q<VisualElement>("FearBar");

        m_Batterybar = uiDocument.rootVisualElement
            .Q<VisualElement>("BatteryBar");

        m_Cellbar = uiDocument.rootVisualElement
            .Q<VisualElement>("BatteryCellBar");

        m_Level3Text = uiDocument.rootVisualElement
            .Q<Label>("Level3Text");

        SetFearValue(0f);
        SetBatteryValue(m_BatteryValue);
        SetCellValue(m_CellValue);

        if (m_Level3Text != null)
            m_Level3Text.style.display = DisplayStyle.None;

        m_WinText = uiDocument.rootVisualElement
        .Q<Label>("WinText");

        if (m_WinText != null)
            m_WinText.style.display = DisplayStyle.None;
    }

    public void ShowWinMessage()
    {
        if (m_WinText != null)
            m_WinText.style.display = DisplayStyle.Flex;
    }

    public void SetFearValue(float percentage)
    {
        if (m_Fearbar != null)
            m_Fearbar.style.width =
                Length.Percent(100 * percentage);
    }

    public void SetBatteryValue(float percentage)
    {
        m_BatteryValue = percentage;

        if (m_Batterybar != null)
            m_Batterybar.style.width =
                Length.Percent(100 * percentage);
    }

    // Update collected battery cells
    public void SetCellValue(float percentage)
    {
        m_CellValue = percentage;

        if (m_Cellbar != null)
            m_Cellbar.style.width =
                Length.Percent(100 * percentage);
    }

    // Display the level completion message
    public void ShowLevel3Message()
    {
        if (m_Level3Text != null)
            m_Level3Text.style.display = DisplayStyle.Flex;
    }
}