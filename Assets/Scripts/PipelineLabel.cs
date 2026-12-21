using UnityEngine;

public class PipelineLabel : MonoBehaviour
{
    private GUIStyle style;

    private void OnGUI()
    {
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label);
            style.fontSize = Mathf.Max(18, Screen.height / 20);
            style.alignment = TextAnchor.UpperCenter;
            style.normal.textColor = Color.white;
        }
        GUI.Label(new Rect(0f, Screen.height * 0.05f, Screen.width, Screen.height * 0.25f),
            "FADE TO DARK\nPipeline test v" + Application.version, style);
    }
}
