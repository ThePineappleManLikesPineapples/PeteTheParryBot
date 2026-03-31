using UnityEngine;
using UnityEngine.Events;

public class TriggerEvent : MonoBehaviour
{
    public UnityEvent EnterTrigger;
    public UnityEvent ExitTrigger;
    void OnTriggerEnter2D()
    {
        EnterTrigger.Invoke();
    }
    void OnTriggerExit2D()
    {
        ExitTrigger.Invoke();
    }
}
