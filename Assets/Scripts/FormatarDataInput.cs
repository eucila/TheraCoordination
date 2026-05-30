using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;

public class FormatarDataInput : MonoBehaviour, ISelectHandler
{
    private TMP_InputField inputField;
    private string ultimoTextoValido = "";

    void Awake()
    {
        inputField = GetComponent<TMP_InputField>();
    }

    public void OnSelect(BaseEventData eventData)
    {
        // Quando o usuário clicar para digitar, o teclado da Meta abre automaticamente.
        // Este método garante que o input field está focado.
    }

    void Update()
    {
        if (!inputField.isFocused) return;

        string texto = inputField.text;
        string textoNumerico = "";

        // 1. Filtra para aceitar apenas números
        foreach (char c in texto)
        {
            if (char.IsDigit(c))
                textoNumerico += c;
        }

        // 2. Formata automaticamente como DD/MM/AAAA
        if (textoNumerico.Length > 0 && (ultimoTextoValido.Length != textoNumerico.Length || !textoNumerico.Equals(ultimoTextoValido)))
        {
            string formatado = "";
            if (textoNumerico.Length >= 2)
                formatado = textoNumerico.Substring(0, 2);
            if (textoNumerico.Length >= 4)
                formatado += "/" + textoNumerico.Substring(2, 2);
            if (textoNumerico.Length >= 8)
                formatado += "/" + textoNumerico.Substring(4, 4);
            else if (textoNumerico.Length > 4)
                formatado += "/" + textoNumerico.Substring(4);
            else if (textoNumerico.Length > 2)
                formatado += "/" + textoNumerico.Substring(2);
            else
                formatado = textoNumerico;

            inputField.text = formatado;
            inputField.caretPosition = formatado.Length;
            ultimoTextoValido = textoNumerico;
        }
    }
}