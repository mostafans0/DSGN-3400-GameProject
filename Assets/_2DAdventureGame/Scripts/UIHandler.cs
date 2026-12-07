using UnityEngine;
using UnityEngine.UIElements;

public class UIHandler : MonoBehaviour
{
    public static UIHandler instance { get; private set; }

    private VisualElement m_Fearbar;
    private VisualElement m_Batterybar;   
    private float m_BatteryValue = 1f;       

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        UIDocument uiDocument = GetComponent<UIDocument>();
        m_Fearbar = uiDocument.rootVisualElement.Q<VisualElement>("FearBar");
        m_Batterybar = uiDocument.rootVisualElement.Q<VisualElement>("BatteryBar");  
        SetFearValue(0f);
        SetBatteryValue(m_BatteryValue);   
    }

    public void SetFearValue(float percentage)
    {
        m_Fearbar.style.width = Length.Percent(100 * percentage);
    }

    
    public void SetBatteryValue(float percentage)
    {
        m_BatteryValue = percentage;
        if (m_Batterybar != null)
        {
            m_Batterybar.style.width = Length.Percent(100 * percentage);
        }
    }
}