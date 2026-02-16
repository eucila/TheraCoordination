using UnityEngine;

public class BotaoGrabbable : MonoBehaviour
{
    private Renderer rend;
    private Color corOriginal = Color.blue;

    void Start()
    {
        rend = GetComponent<Renderer>();
        rend.material.color = corOriginal;
    }

    public void OnHoverIniciar() => rend.material.color = Color.yellow;
    public void OnHoverFinalizar() => rend.material.color = corOriginal;
    public void OnAgarrar() => rend.material.color = Color.green;
    public void OnSoltar() => rend.material.color = corOriginal;
}