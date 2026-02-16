using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class GerenciadorPontuacao : MonoBehaviour
{
    public int totalBlocosNoJogo = 30;
    public int blocosColocados = 0;
    public int blocosAcertados = 0;
    public float precisaoPercentual = 0f;
    public float velocidadeMedia = 0f;

    public TMP_Text textoBlocosColocados;
    public TMP_Text textoBlocosAcertados;
    public TMP_Text textoPrecisao;
    public TMP_Text textoVelocidadeMedia;

    private List<float> temposDasTentativas = new List<float>();
    private float tempoInicioTentativa;
    private bool tentativaEmAndamento = false;

    void Start()
    {
        ResetarPontuacao();
    }

    public void RegistrarBlocoNaCaixa(bool acertou)
    {
        blocosColocados++;

        if (acertou)
        {
            blocosAcertados++;
        }

        if (blocosColocados > 0)
        {
            precisaoPercentual = (float)blocosAcertados / blocosColocados * 100f;
        }
    }

    public void IniciarTentativa()
    {
        tempoInicioTentativa = Time.time;
        tentativaEmAndamento = true;
    }

    public void FinalizarTentativa(bool blocoFoiParaCaixa)
    {
        if (tentativaEmAndamento)
        {
            float tempoDaTentativa = Time.time - tempoInicioTentativa;

            if (blocoFoiParaCaixa && tempoDaTentativa > 0.5f)
            {
                temposDasTentativas.Add(tempoDaTentativa);
                CalcularVelocidadeMedia();
            }

            tentativaEmAndamento = false;
        }
    }

    void CalcularVelocidadeMedia()
    {
        if (temposDasTentativas.Count > 0)
        {
            float somaTempos = 0f;
            foreach (float tempo in temposDasTentativas)
            {
                somaTempos += tempo;
            }

            float tempoMedio = somaTempos / temposDasTentativas.Count;

            if (tempoMedio > 0)
            {
                velocidadeMedia = 60f / tempoMedio;
            }
        }
    }

    public void AtualizarDashboard()
    {
        if (textoBlocosColocados != null)
        {
            textoBlocosColocados.text = "Colocados: " + blocosColocados + "/" + totalBlocosNoJogo;
        }

        if (textoBlocosAcertados != null)
        {
            textoBlocosAcertados.text = "Acertos: " + blocosAcertados;
        }

        if (textoPrecisao != null)
        {
            textoPrecisao.text = "Precisão: " + precisaoPercentual.ToString("F1") + "%";
        }

        if (textoVelocidadeMedia != null)
        {
            if (velocidadeMedia > 0 && temposDasTentativas.Count > 0)
            {
                textoVelocidadeMedia.text = "Velocidade: " + velocidadeMedia.ToString("F1") + " blocos/min";
            }
            else
            {
                textoVelocidadeMedia.text = "Velocidade: --";
            }
        }
    }

    public void ResetarPontuacao()
    {
        blocosColocados = 0;
        blocosAcertados = 0;
        precisaoPercentual = 0f;
        velocidadeMedia = 0f;
        temposDasTentativas.Clear();
        tentativaEmAndamento = false;
    }
}