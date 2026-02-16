using UnityEngine;
using UnityEngine.Events;

public class VRButtonFinal : MonoBehaviour
{
    public string buttonName = "BtnJogar";
    public UnityEvent OnPressed;

    private Renderer rend;
    private Color originalColor;

    void Start()
    {
        rend = GetComponent<Renderer>();
        originalColor = rend.material.color;
    }

    public void OnHover() => rend.material.color = Color.yellow;
    public void OnHoverEnd() => rend.material.color = originalColor;
    public void OnSelect()
    {
        rend.material.color = Color.green;
        OnPressed.Invoke();
        FindFirstObjectByType<VRMenuManager>()?.OnButtonPressed(buttonName);
    }
}