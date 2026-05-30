using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Text;

public class GerenciadorPacientes : MonoBehaviour
{
    private string supabaseUrl = "https://vrusstrktfevdgvfkvix.supabase.co/rest/v1/Resultados";
    private string supabaseKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6InZydXNzdHJrdGZldmRndmZrdml4Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3Nzc4MDA4NDUsImV4cCI6MjA5MzM3Njg0NX0.eQ26wbzPIsZBvuht2xH-xdbO7ldX73HnSPdciKiIdio";  // ?? COLE SUA CHAVE AQUI!

    [System.Serializable]
    private class PacienteResposta
    {
        public int id;
        public string nome;
        public string data_nascimento;
    }

    [System.Serializable]
    private class PacienteRegistro
    {
        public string nome;
        public string data_nascimento;
    }

    // Buscar paciente pelo nome (login)
    public IEnumerator BuscarPaciente(string nome, System.Action<int> onSucesso, System.Action<string> onErro)
    {
        string url = $"{supabaseUrl}/rest/v1/pacientes?select=*&nome=eq.{nome}";

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            request.SetRequestHeader("apikey", supabaseKey);
            request.SetRequestHeader("Authorization", $"Bearer {supabaseKey}");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                string resposta = request.downloadHandler.text;
                Debug.Log($"Resposta busca: {resposta}");

                if (resposta != "[]" && resposta.Length > 2)
                {
                    int id = ExtrairId(resposta);
                    if (id > 0)
                    {
                        onSucesso?.Invoke(id);
                    }
                    else
                    {
                        onErro?.Invoke("Erro ao extrair ID");
                    }
                }
                else
                {
                    onErro?.Invoke("Paciente não encontrado");
                }
            }
            else
            {
                onErro?.Invoke(request.error);
            }
        }
    }

    // Registrar novo paciente
    public IEnumerator RegistrarPaciente(string nome, string dataNascimento, System.Action<int> onSucesso, System.Action<string> onErro)
    {
        string url = $"{supabaseUrl}/rest/v1/pacientes";

        string json = $"{{\"nome\":\"{nome}\",\"data_nascimento\":\"{dataNascimento}\"}}";

        Debug.Log($"Registrando: {json}");

        using (UnityWebRequest request = new UnityWebRequest(url, "POST"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("apikey", supabaseKey);
            request.SetRequestHeader("Authorization", $"Bearer {supabaseKey}");
            request.SetRequestHeader("Prefer", "return=representation");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                string resposta = request.downloadHandler.text;
                Debug.Log($"Resposta registro: {resposta}");

                int id = ExtrairId(resposta);
                if (id > 0)
                {
                    onSucesso?.Invoke(id);
                }
                else
                {
                    onErro?.Invoke("Erro ao extrair ID do registro");
                }
            }
            else
            {
                Debug.LogError($"Erro registro: {request.error}");
                Debug.LogError($"Resposta: {request.downloadHandler.text}");
                onErro?.Invoke(request.error);
            }
        }
    }

    private int ExtrairId(string json)
    {
        // Procura por "id":123
        string procura = "\"id\":";
        int start = json.IndexOf(procura);
        if (start == -1) return 0;

        start += procura.Length;
        int end = json.IndexOf(",", start);
        if (end == -1) end = json.IndexOf("}", start);
        if (end == -1) return 0;

        string idStr = json.Substring(start, end - start);
        int id;
        if (int.TryParse(idStr, out id))
            return id;

        return 0;
    }
}