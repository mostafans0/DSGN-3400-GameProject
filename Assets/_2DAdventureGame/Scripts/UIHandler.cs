using UnityEngine;
using UnityEngine.UIElements;

public class UIHandler : MonoBehaviour
{
    public static UIHandler instance { get; private set; }

    private VisualElement m_Fearbar;

    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        UIDocument uiDocument = GetComponent<UIDocument>();
        m_Fearbar = uiDocument.rootVisualElement.Q<VisualElement>("FearBar");
        SetFearValue(0f);
    }

    public void SetFearValue(float percentage)
    {
        m_Fearbar.style.width = Length.Percent(100 * percentage);
    }
}