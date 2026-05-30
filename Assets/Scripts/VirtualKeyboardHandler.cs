using System;
using UnityEngine;
using Microsoft.MixedReality.Toolkit.Experimental.UI;
using TMPro;

public class VirtualKeyboardHandler : MonoBehaviour
{
    public NonNativeKeyboard keyboard;

    public TMP_InputField inputLoginNome;
    public TMP_InputField inputLoginData;
    public TMP_InputField inputRegistroNome;
    public TMP_InputField inputRegistroData;

    private TMP_InputField campoAtivo;
    private string ultimoTexto = "";

    void Start()
    {
        if (keyboard != null)
        {
            keyboard.OnTextUpdated += AtualizarCampo;
        }

        ConfigurarCampo(inputLoginNome);
        ConfigurarCampo(inputLoginData);
        ConfigurarCampo(inputRegistroNome);
        ConfigurarCampo(inputRegistroData);
    }

    void ConfigurarCampo(TMP_InputField campo)
    {
        if (campo != null)
        {
            campo.onSelect.AddListener((texto) => {
                campoAtivo = campo;
                ultimoTexto = campo.text;
                if (keyboard != null)
                {
                    keyboard.InputField.text = campo.text;
                    keyboard.PresentKeyboard();
                }
            });
        }
    }

    void AtualizarCampo(string texto)
    {
        if (campoAtivo != null)
        {
            campoAtivo.text = texto;
            ultimoTexto = texto;
        }
    }

    void Update()
    {
        // Backup: se o texto sumiu, restaura
        if (campoAtivo != null && keyboard != null && !keyboard.gameObject.activeInHierarchy)
        {
            if (string.IsNullOrEmpty(campoAtivo.text) && !string.IsNullOrEmpty(ultimoTexto))
            {
                campoAtivo.text = ultimoTexto;
            }
        }
    }

    void OnDestroy()
    {
        if (keyboard != null)
        {
            keyboard.OnTextUpdated -= AtualizarCampo;
        }
    }
} 