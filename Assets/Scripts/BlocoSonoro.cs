using UnityEngine;

public class BlocoSonoro : MonoBehaviour
{
    private SoundManager som;
    private GerenciadorPontuacao gerenciador;
    private Vector3 posicaoInicial;
    private bool estavaNaMao = false;

    void Start()
    {
        som = FindObjectOfType<SoundManager>();
        gerenciador = FindObjectOfType<GerenciadorPontuacao>();
        posicaoInicial = transform.position;
    }

    void Update()
    {
        float distancia = Vector3.Distance(transform.position, posicaoInicial);
        bool agoraNaMao = distancia > 0.3f;

        if (agoraNaMao && !estavaNaMao)
        {
            if (som != null)
            {
                som.TocarSomPegarBloco();
            }

            if (gerenciador != null)
            {
                gerenciador.IniciarTentativa();
            }

            estavaNaMao = true;
        }
        else if (!agoraNaMao && estavaNaMao)
        {
            estavaNaMao = false;
        }
    }

    public void BlocoEntrouNaCaixa()
    {
        estavaNaMao = false;
    }
}