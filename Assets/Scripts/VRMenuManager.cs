using UnityEngine;

public class VRMenuManager : MonoBehaviour
{
    public GameObject menuPanel;
    public GameObject environmentSelector;
    public GameObject tutorialPanel;

    public void OnButtonPressed(string buttonName)
    {
        switch (buttonName)
        {
            case "BtnJogar":
                if (menuPanel != null) menuPanel.SetActive(false);
                if (environmentSelector != null) environmentSelector.SetActive(true);
                break;

            case "BtnTutorial":
                if (menuPanel != null) menuPanel.SetActive(false);
                if (tutorialPanel != null) tutorialPanel.SetActive(true);
                break;

            case "BtnOpcoes":
                // Implementar painel de opções depois
                Debug.Log("Opções pressionado");
                break;

            case "BtnSair":
                Application.Quit();
                break;
        }
    }
}