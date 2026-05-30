using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Text;

public class SalvarScore : MonoBehaviour
{
    private string supabaseUrl = "https://vrusstrktfevdgvfkvix.supabase.co/rest/v1/Resultados";
    private string supabaseKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6InZydXNzdHJrdGZldmRndmZrdml4Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3Nzc4MDA4NDUsImV4cCI6MjA5MzM3Njg0NX0.eQ26wbzPIsZBvuht2xH-xdbO7ldX73HnSPdciKiIdio";  // ⚠️ COLE SUA CHAVE AQUI!

    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    public void SalvarTodosDados(
        string nomePaciente,
        int blocosColocados,
        int blocosAcertados,
        float precisao,
        float velocidade
    )
    {
        StartCoroutine(EnviarDados(nomePaciente, blocosColocados, blocosAcertados, precisao, velocidade));
    }

    IEnumerator EnviarDados(string nome, int colocados, int acertados, float precisao, float velocidade)
    {
        // ⚠️ NOVO: pegar o ID do paciente que está logado
        int pacienteId = TelaAcessoPaciente.pacienteIdAtual;

        // JSON com paciente_id
        string json = $@"{{
            ""paciente"": ""{nome}"",
            ""paciente_id"": {pacienteId},
            ""blocos_colocados"": {colocados},
            ""blocos_acertados"": {acertados},
            ""precisao"": {precisao},
            ""velocidade"": {velocidade}
        }}";

        Debug.Log($"Enviando JSON: {json}");

        using (UnityWebRequest request = new UnityWebRequest(supabaseUrl, "POST"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("apikey", supabaseKey);
            request.SetRequestHeader("Authorization", $"Bearer {supabaseKey}");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log($"[Supabase] ✅ DADOS SALVOS! Paciente: {nome}, Acertos: {acertados}/{colocados}");
            }
            else
            {
                Debug.LogError($"[Supabase] ❌ ERRO: {request.responseCode} - {request.error}");
                Debug.LogError($"Resposta: {request.downloadHandler.text}");
            }
        }
    }
}