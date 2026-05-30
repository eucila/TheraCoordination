using UnityEngine;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    public GameObject panelMenu;
    public GameObject panelSelecaoAmbiente;
    public GameObject panelTutorial;
    public GameObject panelOpcoes;

    // NOVO: Referência para o painel de login
    public GameObject panelLoginRegistro;

    void Start()
    {
        // NOVO: Verificar se já está logado
        if (TelaAcessoPaciente.pacienteIdAtual == 0)
        {
            // Mostra tela de login primeiro
            MostrarLogin();
        }
        else
        {
            // Já está logado, vai direto pro menu
            MostrarMenuPrincipal();
        }
    }

    // NOVO: Método para mostrar o login
    public void MostrarLogin()
    {
        TocarSomClique();

        // Esconde todos os menus do jogo
        panelMenu.SetActive(false);
        if (panelSelecaoAmbiente != null) panelSelecaoAmbiente.SetActive(false);
        if (panelTutorial != null) panelTutorial.SetActive(false);
        if (panelOpcoes != null) panelOpcoes.SetActive(false);

        // Mostra o painel de login
        if (panelLoginRegistro != null)
            panelLoginRegistro.SetActive(true);
    }

    // NOVO: Método chamado APÓS o login bem-sucedido
    public void OnLoginSucesso()
    {
        TocarSomClique();

        // Esconde o painel de login
        if (panelLoginRegistro != null)
            panelLoginRegistro.SetActive(false);

        // Mostra o menu principal
        MostrarMenuPrincipal();
    }

    public void MostrarMenuPrincipal()
    {
        TocarSomClique();
        panelMenu.SetActive(true);
        if (panelSelecaoAmbiente != null) panelSelecaoAmbiente.SetActive(false);
        if (panelTutorial != null) panelTutorial.SetActive(false);
        if (panelOpcoes != null) panelOpcoes.SetActive(false);
    }

    public void MostrarSelecaoAmbiente()
    {
        TocarSomClique();
        panelMenu.SetActive(false);
        if (panelSelecaoAmbiente != null) panelSelecaoAmbiente.SetActive(true);
        if (panelTutorial != null) panelTutorial.SetActive(false);
        if (panelOpcoes != null) panelOpcoes.SetActive(false);
    }

    public void MostrarTutorial()
    {
        TocarSomClique();
        panelMenu.SetActive(false);
        if (panelSelecaoAmbiente != null) panelSelecaoAmbiente.SetActive(false);
        if (panelTutorial != null) panelTutorial.SetActive(true);
        if (panelOpcoes != null) panelOpcoes.SetActive(false);
    }

    public void MostrarOpcoes()
    {
        TocarSomClique();
        panelMenu.SetActive(false);
        if (panelSelecaoAmbiente != null) panelSelecaoAmbiente.SetActive(false);
        if (panelTutorial != null) panelTutorial.SetActive(false);
        if (panelOpcoes != null) panelOpcoes.SetActive(true);
        ConfigurarSliderVolume();
    }

    public void SairDoJogo()
    {
        TocarSomClique();
        Application.Quit();
    }

    public void ConfigurarSliderVolume()
    {
        Slider sliderVolume = panelOpcoes.GetComponentInChildren<Slider>();
        if (sliderVolume != null && SoundManager.instance != null)
        {
            float volumeAtual = SoundManager.instance.GetVolumeAmbiente() / 0.3f;
            sliderVolume.value = volumeAtual;
            sliderVolume.onValueChanged.RemoveAllListeners();
            sliderVolume.onValueChanged.AddListener(MudarVolume);
        }
    }

    public void MudarVolume(float volume)
    {
        if (SoundManager.instance != null)
        {
            SoundManager.instance.MudarVolumeGeral(volume);
        }
    }

    private void TocarSomClique()
    {
        if (SoundManager.instance != null)
            SoundManager.instance.TocarSomClique();
    }
}