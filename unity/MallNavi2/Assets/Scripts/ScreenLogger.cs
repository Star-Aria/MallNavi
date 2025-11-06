using UnityEngine;
using TMPro;

public class ScreenLogger : MonoBehaviour
{
    public TMP_Text debugText; // ÍÏµ½ TMP_Text ÒýÓÃ
    private string logStr = "";

    public void Log(string message)
    {
        logStr += message + "\n";
        debugText.text = logStr;
    }

    public void Clear()
    {
        logStr = "";
        debugText.text = "";
    }
}