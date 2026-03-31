using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ModeManager : MonoBehaviour
{
    public static ModeManager Instance;
    public GameObject NormalButton;
    public GameObject FragileButton;
    public GameObject EndlessButton;
    public TextMeshProUGUI ScoreTextbox;
    public Color normalColor;
    public Color pressedColor;
    public float currentmode = 1;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(ModeManager.Instance);
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        NormalButton.GetComponent<Image>().color = pressedColor;
        FragileButton.GetComponent<Image>().color = normalColor;
        EndlessButton.GetComponent<Image>().color = normalColor;
        currentmode = 1;
        ScoreTextbox.text = PlayerPrefs.GetFloat("normalscore").ToString();
    }

    public void ChangeMode(GameObject buttonPressed)
    {
        if (buttonPressed == NormalButton)
        {
            NormalButton.GetComponent<Image>().color = pressedColor;
            FragileButton.GetComponent<Image>().color = normalColor;
            EndlessButton.GetComponent<Image>().color = normalColor;
            currentmode = 1;
            ScoreTextbox.text = PlayerPrefs.GetFloat("normalscore").ToString();
        }
        else if (buttonPressed == FragileButton)
        {
            NormalButton.GetComponent<Image>().color = normalColor;
            FragileButton.GetComponent<Image>().color = pressedColor;
            EndlessButton.GetComponent<Image>().color = normalColor;
            currentmode = 2;
            ScoreTextbox.text = PlayerPrefs.GetFloat("fragilescore").ToString();
        }
        else if (buttonPressed == EndlessButton)
        {
            NormalButton.GetComponent<Image>().color = normalColor;
            FragileButton.GetComponent<Image>().color = normalColor;
            EndlessButton.GetComponent<Image>().color = pressedColor;
            currentmode = 3;
            ScoreTextbox.text = PlayerPrefs.GetFloat("endlessscore").ToString();
        }
    }
}
