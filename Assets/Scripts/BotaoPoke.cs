using UnityEngine;

public class BotaoPoke : MonoBehaviour
{
    private Renderer rend;
    private Color corOriginal = Color.blue;

    void Start()
    {
        rend = GetComponent<Renderer>();
        rend.material.color = corOriginal;
    }

    public void QuandoDedoEntrar() => rend.material.color = Color.yellow;
    public void QuandoDedoSair() => rend.material.color = corOriginal;
    public void QuandoClicar() => rend.material.color = Color.green;
}