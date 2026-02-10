using UnityEngine;

public class HUDController : MonoBehaviour
{
    private string weaponName = "Buff Gun (1)";
    private float hitMarkerUntil;
    private Color hitMarkerColor = Color.white;
    private bool showEnd;
    private string endSummary;
    private string endLogPath;
    private float payoffFlashUntil;

    public void SetWeaponName(string value) => weaponName = value;

    public void ShowHitMarker(Color color)
    {
        hitMarkerColor = color;
        hitMarkerUntil = Time.time + 0.08f;
    }

    public void PlayPayoffFeedback()
    {
        payoffFlashUntil = Time.time + 0.12f;
    }

    public void ShowEndScreen(string summary, string logPath)
    {
        showEnd = true;
        endSummary = summary;
        endLogPath = logPath;
    }

    private void OnGUI()
    {
        float cx = Screen.width * 0.5f;
        float cy = Screen.height * 0.5f;

        GUI.Label(new Rect(12, 12, 420, 24), $"Weapon: {weaponName}  |  LMB Fire  1/2 Switch  R Restart");

        GUI.color = Color.white;
        GUI.Label(new Rect(cx - 4, cy - 10, 20, 20), ".");

        if (Time.time < hitMarkerUntil)
        {
            GUI.color = hitMarkerColor;
            GUI.Label(new Rect(cx - 20, cy - 20, 40, 40), "x");
        }

        if (Time.time < payoffFlashUntil)
        {
            Color prev = GUI.color;
            GUI.color = new Color(1f, 0.3f, 0.3f, 0.35f);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = prev;
        }

        if (showEnd)
        {
            GUI.color = new Color(0f, 0f, 0f, 0.8f);
            GUI.DrawTexture(new Rect(Screen.width * 0.15f, Screen.height * 0.15f, Screen.width * 0.7f, Screen.height * 0.7f), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(new Rect(Screen.width * 0.2f, Screen.height * 0.2f, Screen.width * 0.6f, 30f), "Test Complete");
            GUI.TextArea(new Rect(Screen.width * 0.2f, Screen.height * 0.27f, Screen.width * 0.6f, Screen.height * 0.5f), endSummary + "\n\nLog:\n" + endLogPath);
        }
    }
}
