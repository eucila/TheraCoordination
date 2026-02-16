using UnityEngine;
using UnityEngine.Events;

public class OculusPokeButton : MonoBehaviour
{
    [Header("Configurações")]
    public string buttonName = "BtnJogar";
    public Color normalColor = Color.blue;
    public Color pressedColor = Color.green;

    [Header("Evento ao Pressionar")]
    public UnityEvent OnButtonPressed;

    private Renderer buttonRenderer;

    void Start()
    {
        buttonRenderer = GetComponent<Renderer>();
        buttonRenderer.material.color = normalColor;
    }

    public void HandlePointerEnter()
    {
        buttonRenderer.material.color = Color.yellow;
    }

    public void HandlePointerExit()
    {
        buttonRenderer.material.color = normalColor;
    }

    public void HandlePointerClick()
    {
        buttonRenderer.material.color = pressedColor;

        OnButtonPressed.Invoke();

        VRMenuManager menuManager = FindFirstObjectByType<VRMenuManager>();
        if (menuManager != null)
        {
            menuManager.OnButtonPressed(buttonName);
        }
    }
}