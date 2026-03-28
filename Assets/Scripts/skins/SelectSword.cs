using UnityEngine;

public class SelectedSkinHighlight : MonoBehaviour
{
    public Renderer[] swordRenderers;
    public Color selectedColor = new Color(1f, 0.8f, 0f);
    public Color normalColor = Color.white;

    private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

    /// <summary>Sets this sword display as selected or deselected visually.</summary>
    public void SetSelected(bool selected)
    {
        Color target = selected ? selectedColor : normalColor;
        foreach (Renderer r in swordRenderers)
        {
            foreach (Material m in r.materials)
            {
                m.SetColor(EmissionColor, selected ? target * 0.6f : Color.black);
            }
        }
    }
}
