using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class TelaAcessoPaciente : MonoBehaviour
{
    [Header("Painéis")]
    public GameObject painelLogin;
    public GameObject painelRegistro;

    [Header("Login")]
    public TMP_InputField inputLoginNome;
    public Button botaoLogin;
    public Button botaoIrParaRegistro;

    [Header("Registro")]
    public TMP_InputField inputRegistroNome;
    public TMP_InputField inputRegistroData;
    public Button botaoRegistrar;
    public Button botaoVoltarLogin;

    [Header("Mensagens")]
    public TextMeshProUGUI mensagemTexto;

    [Header("Menu Principal")]
    public GameObject menuPrincipalObj;

    // ID do paciente logado (estático para outros scripts acessarem)
    public static int pacienteIdAtual = 0;
    public static string pacienteNomeAtual = "";

    private GerenciadorPacientes gerenciador;

    void Start()
    {
        gerenciador = GetComponent<GerenciadorPacientes>();

        // Garantir que o menu principal começa desativado
        if (menuPrincipalObj != null)
            menuPrincipalObj.SetActive(false);

        // Mostrar painel de login no início
        MostrarPainelLogin();
    }

    public void MostrarPainelLogin()
    {
        if (painelLogin != null) painelLogin.SetActive(true);
        if (painelRegistro != null) painelRegistro.SetActive(false);
        if (menuPrincipalObj != null) menuPrincipalObj.SetActive(false);
        if (mensagemTexto != null) mensagemTexto.text = "";
    }

    public void MostrarPainelRegistro()
    {
        if (painelLogin != null) painelLogin.SetActive(false);
        if (painelRegistro != null) painelRegistro.SetActive(true);
        if (menuPrincipalObj != null) menuPrincipalObj.SetActive(false);
        if (mensagemTexto != null) mensagemTexto.text = "";
    }

    public void FazerLogin()
    {
        string nome = inputLoginNome.text.Trim();

        if (string.IsNullOrEmpty(nome))
        {
            if (mensagemTexto != null) mensagemTexto.text = "Digite seu nome!";
            return;
        }

        if (mensagemTexto != null) mensagemTexto.text = "Buscando...";

        StartCoroutine(gerenciador.BuscarPaciente(nome,
            (id) => {
                pacienteIdAtual = id;
                pacienteNomeAtual = nome;

                if (mensagemTexto != null) mensagemTexto.text = "Login bem-sucedido!";

                // DESATIVAR painéis de acesso
                if (painelLogin != null) painelLogin.SetActive(false);
                if (painelRegistro != null) painelRegistro.SetActive(false);

                // ATIVAR menu principal
                if (menuPrincipalObj != null)
                {
                    menuPrincipalObj.SetActive(true);
                }
            },
            (erro) => {
                if (mensagemTexto != null) mensagemTexto.text = "Paciente não encontrado! Registre-se.";
            }
        ));
    }

    public void FazerRegistro()
    {
        string nome = inputRegistroNome.text.Trim();
        string data = inputRegistroData.text.Trim();

        if (string.IsNullOrEmpty(nome))
        {
            if (mensagemTexto != null) mensagemTexto.text = "Digite seu nome!";
            return;
        }

        if (string.IsNullOrEmpty(data) || !ValidarData(data))
        {
            if (mensagemTexto != null) mensagemTexto.text = "Data inválida! Use DD/MM/AAAA";
            return;
        }

        string[] partes = data.Split('/');
        string dataSupabase = $"{partes[2]}-{partes[1]}-{partes[0]}";

        if (mensagemTexto != null) mensagemTexto.text = "Registrando...";

        StartCoroutine(gerenciador.RegistrarPaciente(nome, dataSupabase,
            (id) => {
                pacienteIdAtual = id;
                pacienteNomeAtual = nome;

                if (mensagemTexto != null) mensagemTexto.text = "Registrado com sucesso!";

                // Limpar campos
                inputRegistroNome.text = "";
                inputRegistroData.text = "";

                // DESATIVAR painéis de acesso
                if (painelLogin != null) painelLogin.SetActive(false);
                if (painelRegistro != null) painelRegistro.SetActive(false);

                // ATIVAR menu principal
                if (menuPrincipalObj != null)
                {
                    menuPrincipalObj.SetActive(true);
                }
            },
            (erro) => {
                if (mensagemTexto != null) mensagemTexto.text = $"Erro: {erro}";
            }
        ));
    }

    private bool ValidarData(string data)
    {
        string[] partes = data.Split('/');
        if (partes.Length != 3) return false;

        int dia, mes, ano;
        if (!int.TryParse(partes[0], out dia)) return false;
        if (!int.TryParse(partes[1], out mes)) return false;
        if (!int.TryParse(partes[2], out ano)) return false;

        if (dia < 1 || dia > 31) return false;
        if (mes < 1 || mes > 12) return false;
        if (ano < 1900 || ano > 2025) return false;

        return true;
    }
}