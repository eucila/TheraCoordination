using UnityEngine;
using UnityEngine.Events;

public class SimpleButton : MonoBehaviour
{
    public UnityEvent OnButtonPress;

    public void PressButton()
    {
        OnButtonPress.Invoke();
    }
}