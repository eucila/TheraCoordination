using UnityEngine;

public class UniversalButton : MonoBehaviour
{
    public string buttonName = "BtnJogar";
    private Renderer buttonRenderer;

    void Start()
    {
        buttonRenderer = GetComponent<Renderer>();
    }

    public void HandleButtonPress()
    {
        buttonRenderer.material.color = Color.green;
        FindFirstObjectByType<VRMenuManager>()?.OnButtonPressed(buttonName);
    }

    public void HandleHoverStart() => buttonRenderer.material.color = Color.yellow;
    public void HandleHoverEnd() => buttonRenderer.material.color = Color.blue;
}