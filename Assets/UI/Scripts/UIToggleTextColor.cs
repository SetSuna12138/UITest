using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIToggleTextColor : MonoBehaviour
{
    [Header("颜色配置")]
    [SerializeField] private Color selected;
    [SerializeField] private Color normal;
    [SerializeField] private TMP_Text text;

    private Toggle toggle;
    

    private void Awake()
    {
        toggle = GetComponent<Toggle>();
    }

    private void OnEnable()
    {
        if (toggle == null)
            return;

        toggle.onValueChanged.AddListener(OnToggleChanged);

        OnToggleChanged(toggle.isOn);
    }

    private void OnDisable()
    {
        if (toggle == null)
            return;

        toggle.onValueChanged.RemoveListener(OnToggleChanged);
    }

    private void OnToggleChanged(bool isOn)
    {
        if (text == null) return;

        text.color = isOn ? selected : normal;
    }
}
