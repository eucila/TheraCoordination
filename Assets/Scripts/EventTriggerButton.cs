using UnityEngine;
using UnityEngine.Events;

public class EventTriggerButton : MonoBehaviour
{
    public string buttonName = "BtnJogar";
    public Color normalColor = Color.blue;
    public Color hoverColor = Color.yellow;
    public Color pressedColor = Color.green;
    public UnityEvent OnClick;

    private Renderer buttonRenderer;

    void Start()
    {
        buttonRenderer = GetComponent<Renderer>();
        buttonRenderer.material.color = normalColor;
    }

    public void OnPointerEnter() => buttonRenderer.material.color = hoverColor;
    public void OnPointerExit() => buttonRenderer.material.color = normalColor;
    public void OnPointerClick()
    {
        buttonRenderer.material.color = pressedColor;
        OnClick.Invoke();
        FindFirstObjectByType<VRMenuManager>()?.OnButtonPressed(buttonName);
    }
}