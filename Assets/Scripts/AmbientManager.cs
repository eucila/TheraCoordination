using UnityEngine;
using UnityEngine.SceneManagement;

public class AmbienteManager : MonoBehaviour
{
    public static AmbienteManager instance;

    public string cenaFloresta = "CenaFloresta";
    public string cenaQuarto = "CenaQuarto";
    public string cenaJardim = "CenaJardim";

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void CarregarCena(string nomeCena)
    {
        SceneManager.LoadScene(nomeCena);
    }
}