using UnityEngine;

public class BotaoSimples : MonoBehaviour
{
    private Renderer rend;
    private Color corOriginal = Color.blue;

    void Start()
    {
        rend = GetComponent<Renderer>();
        rend.material.color = corOriginal;
    }

    public void OnHoverEnter() => rend.material.color = Color.yellow;
    public void OnHoverExit() => rend.material.color = corOriginal;
    public void OnSelect() => rend.material.color = Color.green;
}