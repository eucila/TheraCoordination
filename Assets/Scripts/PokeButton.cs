using UnityEngine;

public class PokeButton : MonoBehaviour
{
    private Renderer buttonRenderer;
    private Color originalColor = Color.blue;

    void Start()
    {
        buttonRenderer = GetComponent<Renderer>();
        buttonRenderer.material.color = originalColor;
    }

    public void OnPokeEnter()
    {
        buttonRenderer.material.color = Color.yellow;
    }

    public void OnPokeExit()
    {
        buttonRenderer.material.color = originalColor;
    }

    public void OnPokePress()
    {
        buttonRenderer.material.color = Color.green;

        VRMenuManager menuManager = FindFirstObjectByType<VRMenuManager>();
        if (menuManager != null)
        {
            menuManager.OnButtonPressed(gameObject.name);
        }
    }
}