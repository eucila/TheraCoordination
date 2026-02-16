using UnityEngine;
using UnityEngine.SceneManagement;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    [Header("Sons de Efeito")]
    public AudioClip somClique;
    public AudioClip somPegarBloco;
    public AudioClip somAcerto;
    public AudioClip somErro;
    public AudioClip somDashboard;
    public AudioClip somTimerTick;

    [Header("Músicas de Fundo")]
    public AudioClip musicaMenu;
    public AudioClip musicaFloresta;
    public AudioClip musicaQuarto;
    public AudioClip musicaJardim;

    [Header("Sons Ambiente")]
    public AudioClip somAmbienteMenu;
    public AudioClip somAmbienteFloresta;
    public AudioClip somAmbienteQuarto;
    public AudioClip somAmbienteJardim;

    private AudioSource audioSource;
    private AudioSource musicaSource;
    private AudioSource ambienteSource;
    private AudioSource timerSource;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        ConfigurarAudioSources();
    }

    void Start()
    {
        float volumeSalvo = PlayerPrefs.GetFloat("VolumeGeral", 0.7f);
        MudarVolumeGeral(volumeSalvo);

        SceneManager.sceneLoaded += OnCenaCarregada;
        TocarMusicaParaCena(SceneManager.GetActiveScene().name);
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnCenaCarregada;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnCenaCarregada;
    }

    void ConfigurarAudioSources()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        musicaSource = gameObject.AddComponent<AudioSource>();
        musicaSource.loop = true;
        musicaSource.volume = 0.4f;
        musicaSource.playOnAwake = false;

        ambienteSource = gameObject.AddComponent<AudioSource>();
        ambienteSource.loop = true;
        ambienteSource.volume = 0.3f;
        ambienteSource.playOnAwake = false;

        timerSource = gameObject.AddComponent<AudioSource>();
        timerSource.loop = false;
        timerSource.volume = 0.2f;
        timerSource.playOnAwake = false;
    }

    void OnCenaCarregada(Scene cena, LoadSceneMode modo)
    {
        TocarMusicaParaCena(cena.name);
    }

    void TocarMusicaParaCena(string nomeCena)
    {
        AudioClip novaMusica = null;
        AudioClip novoAmbiente = null;

        if (nomeCena == "MenuScene")
        {
            novaMusica = musicaMenu;
            novoAmbiente = somAmbienteMenu;
        }
        else if (nomeCena == "CenaFloresta")
        {
            novaMusica = musicaFloresta;
            novoAmbiente = somAmbienteFloresta;
        }
        else if (nomeCena == "CenaQuarto")
        {
            novaMusica = musicaQuarto;
            novoAmbiente = somAmbienteQuarto;
        }
        else if (nomeCena == "CenaJardim")
        {
            novaMusica = musicaJardim;
            novoAmbiente = somAmbienteJardim;
        }

        if (novaMusica != null && musicaSource != null)
        {
            if (musicaSource.clip != novaMusica || !musicaSource.isPlaying)
            {
                musicaSource.clip = novaMusica;
                musicaSource.Play();
            }
        }

        if (novoAmbiente != null && ambienteSource != null)
        {
            if (ambienteSource.clip != novoAmbiente || !ambienteSource.isPlaying)
            {
                ambienteSource.clip = novoAmbiente;
                ambienteSource.Play();
            }
        }
    }

    public void TocarSomClique()
    {
        TocarSom(somClique);
    }

    public void TocarSomPegarBloco()
    {
        TocarSom(somPegarBloco);
    }

    public void TocarSomAcerto()
    {
        TocarSom(somAcerto);
    }

    public void TocarSomErro()
    {
        TocarSom(somErro);
    }

    public void TocarSomDashboard()
    {
        TocarSom(somDashboard);
    }

    public void TocarSomTimerTick()
    {
        if (somTimerTick != null && timerSource != null)
        {
            timerSource.Stop();
            timerSource.PlayOneShot(somTimerTick);
        }
    }

    public void PararSomTimer()
    {
        if (timerSource != null && timerSource.isPlaying)
        {
            timerSource.Stop();
        }
    }

    private void TocarSom(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    public void MudarVolumeGeral(float novoVolume)
    {
        if (musicaSource != null) musicaSource.volume = novoVolume * 0.4f;
        if (ambienteSource != null) ambienteSource.volume = novoVolume * 0.3f;
        if (audioSource != null) audioSource.volume = novoVolume;
        if (timerSource != null) timerSource.volume = novoVolume * 0.2f;

        PlayerPrefs.SetFloat("VolumeGeral", novoVolume);
        PlayerPrefs.Save();
    }

    public void MudarVolumeMusica(float novoVolume)
    {
        if (musicaSource != null) musicaSource.volume = novoVolume;
    }

    public void MudarVolumeAmbiente(float novoVolume)
    {
        if (ambienteSource != null) ambienteSource.volume = novoVolume;
    }

    public void MudarVolumeEfeitos(float novoVolume)
    {
        if (audioSource != null) audioSource.volume = novoVolume;
        if (timerSource != null) timerSource.volume = novoVolume * 0.2f;
    }

    public float GetVolumeMusica()
    {
        return musicaSource != null ? musicaSource.volume : 0.4f;
    }

    public float GetVolumeAmbiente()
    {
        return ambienteSource != null ? ambienteSource.volume : 0.3f;
    }

    public float GetVolumeEfeitos()
    {
        return audioSource != null ? audioSource.volume : 1f;
    }
}