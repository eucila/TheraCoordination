using UnityEngine;
using UnityEngine.Events;

public class XRButton : MonoBehaviour
{
    [Header("Configurações")]
    public string buttonName = "BtnJogar";

    [Header("Evento ao Pressionar")]
    public UnityEvent OnPressed;

    private Renderer buttonRenderer;
    private Color originalColor;

    void Start()
    {
        buttonRenderer = GetComponent<Renderer>();
        originalColor = buttonRenderer.material.color;
    }

    public void OnHoverEnter()
    {
        buttonRenderer.material.color = Color.yellow;
    }

    public void OnHoverExit()
    {
        buttonRenderer.material.color = originalColor;
    }

    public void OnSelect()
    {
        buttonRenderer.material.color = Color.green;

        OnPressed.Invoke();

        FindFirstObjectByType<VRMenuManager>()?.OnButtonPressed(buttonName);
    }
}