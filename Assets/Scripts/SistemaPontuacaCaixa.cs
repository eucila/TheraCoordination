using UnityEngine;

public class SistemaPontuacaoCaixa : MonoBehaviour
{
    public string tagEsperada;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Azul") || other.CompareTag("Vermelho") || other.CompareTag("Verde"))
        {
            GerenciadorPontuacao gerenciador = FindObjectOfType<GerenciadorPontuacao>();
            SoundManager som = FindObjectOfType<SoundManager>();

            if (gerenciador != null)
            {
                gerenciador.FinalizarTentativa(true);

                bool acertou = other.CompareTag(tagEsperada);
                gerenciador.RegistrarBlocoNaCaixa(acertou);

                if (som != null)
                {
                    if (acertou)
                    {
                        som.TocarSomAcerto();
                    }
                    else
                    {
                        som.TocarSomErro();
                    }
                }

                BlocoSonoro blocoSom = other.GetComponent<BlocoSonoro>();
                if (blocoSom != null)
                {
                    blocoSom.BlocoEntrouNaCaixa();
                }
            }
        }
    }
}