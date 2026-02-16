using UnityEngine;

public class BlocoGrabbableTracker : MonoBehaviour
{
    private GerenciadorPontuacao gerenciador;

    void Start()
    {
        gerenciador = FindObjectOfType<GerenciadorPontuacao>();
    }

    public void QuandoSoltado()
    {
        if (gerenciador != null)
        {
            gerenciador.FinalizarTentativa(false);
        }
    }
}