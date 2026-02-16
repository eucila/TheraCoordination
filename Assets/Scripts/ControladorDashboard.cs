using UnityEngine;
using TMPro;

public class ControladorDashboard : MonoBehaviour
{
    public GameObject panelDashboard;
    public TMP_Text textoBlocosColocados;
    public TMP_Text textoBlocosAcertados;
    public TMP_Text textoPrecisao;
    public TMP_Text textoVelocidade;

    public GerenciadorPontuacao gerenciadorPontos;

    void Start()
    {
        if (panelDashboard != null)
        {
            panelDashboard.SetActive(false);
        }
    }

    public void MostrarDashboard()
    {
        if (panelDashboard != null)
        {
            panelDashboard.SetActive(true);

            SoundManager som = FindObjectOfType<SoundManager>();
            if (som != null)
            {
                som.TocarSomDashboard();
            }

            if (gerenciadorPontos != null)
            {
                gerenciadorPontos.AtualizarDashboard();
            }
        }
    }

    public void EsconderDashboard()
    {
        if (panelDashboard != null)
        {
            panelDashboard.SetActive(false);
        }

        if (gerenciadorPontos != null)
        {
            gerenciadorPontos.ResetarPontuacao();
        }
    }
}