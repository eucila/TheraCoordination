using UnityEngine;
using UnityEngine.UI;

public class BotaoCena : MonoBehaviour
{
    public string nomeDaCena;

    void Start()
    {
        Button btn = GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => CarregarMinhaCena());
        }
    }

    void CarregarMinhaCena()
    {
        if (!string.IsNullOrEmpty(nomeDaCena))
        {
            if (AmbienteManager.instance != null)
            {
                AmbienteManager.instance.CarregarCena(nomeDaCena);
            }
            else
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(nomeDaCena);
            }
        }
    }
}