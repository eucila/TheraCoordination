using UnityEngine;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    public GameObject panelMenu;
    public GameObject panelSelecaoAmbiente;
    public GameObject panelTutorial;
    public GameObject panelOpcoes;

    void Start()
    {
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