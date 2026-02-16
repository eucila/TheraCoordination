using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class ControladorTimer : MonoBehaviour
{
    public TMP_Text textoTimer;
    public Button botaoIniciar;
    public float tempoTotal = 50f;

    private float tempoRestante;
    private bool timerAtivo = false;
    private SoundManager soundManager;
    private bool somTocadoNesteSegundo = false;

    void Start()
    {
        timerAtivo = false;
        soundManager = FindObjectOfType<SoundManager>();

        if (textoTimer != null)
        {
            textoTimer.gameObject.SetActive(false);
        }

        if (botaoIniciar != null)
        {
            botaoIniciar.gameObject.SetActive(true);
        }
    }

    public void IniciarContagem()
    {
        if (timerAtivo) return;

        timerAtivo = true;
        somTocadoNesteSegundo = false;

        if (botaoIniciar != null)
        {
            botaoIniciar.gameObject.SetActive(false);
        }

        if (textoTimer != null)
        {
            textoTimer.gameObject.SetActive(true);
            textoTimer.text = tempoTotal.ToString();
            textoTimer.color = Color.green;
        }

        tempoRestante = tempoTotal;
        StartCoroutine(ContarTempo());
    }

    IEnumerator ContarTempo()
    {
        while (timerAtivo && tempoRestante > 0)
        {
            textoTimer.text = Mathf.CeilToInt(tempoRestante).ToString();

            if (tempoRestante <= 10f)
            {
                textoTimer.color = Color.red;
            }
            else if (tempoRestante <= 20f)
            {
                textoTimer.color = Color.yellow;
            }

            if (tempoRestante > 0 && soundManager != null && !somTocadoNesteSegundo)
            {
                soundManager.TocarSomTimerTick();
                somTocadoNesteSegundo = true;
                StartCoroutine(ResetarFlagSom());
            }

            yield return new WaitForSeconds(1f);
            tempoRestante--;
        }

        TerminarTimer();
    }

    IEnumerator ResetarFlagSom()
    {
        yield return new WaitForSeconds(0.9f);
        somTocadoNesteSegundo = false;
    }

    void TerminarTimer()
    {
        timerAtivo = false;

        if (soundManager != null)
        {
            soundManager.PararSomTimer();
        }

        textoTimer.text = "TEMPO ESGOTADO!";
        textoTimer.color = Color.red;

        ControladorDashboard dashboard = FindObjectOfType<ControladorDashboard>();
        if (dashboard != null)
        {
            dashboard.MostrarDashboard();
        }
    }

    public void MostrarBotaoNovamente()
    {
        if (soundManager != null)
        {
            soundManager.PararSomTimer();
        }

        if (botaoIniciar != null)
        {
            botaoIniciar.gameObject.SetActive(true);
        }

        if (textoTimer != null)
        {
            textoTimer.gameObject.SetActive(false);
        }

        timerAtivo = false;
        somTocadoNesteSegundo = false;
    }

    public void PararTimer()
    {
        timerAtivo = false;

        if (soundManager != null)
        {
            soundManager.PararSomTimer();
        }
    }
}