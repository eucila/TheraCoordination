using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class TecladoVR : MonoBehaviour, ISelectHandler
{
    private TMP_InputField inputField;

    void Start()
    {
        inputField = GetComponent<TMP_InputField>();
        if (inputField == null)
            inputField = GetComponentInChildren<TMP_InputField>();
    }

    public void OnSelect(BaseEventData eventData)
    {
        AbrirTeclado();
    }

    public void AbrirTeclado()
    {
        // Versão mais simples e compatível
        TouchScreenKeyboard.Open("", TouchScreenKeyboardType.Default, false, false, false, false);

        // Foca no input field para receber o texto
        if (inputField != null)
        {
            inputField.ActivateInputField();
        }
    }
}