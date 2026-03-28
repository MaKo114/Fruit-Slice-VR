using UnityEngine;

public class QuitButton : MonoBehaviour
{
    public GameObject skinSelectorUI;
    public GameObject menuUI;

    /// <summary>Called by XR interaction to go back to the main menu.</summary>
    public void BackToMenu()
    {
        skinSelectorUI.SetActive(false);
        menuUI.SetActive(true);
    }

    /// <summary>Called by XR interaction to quit the application.</summary>
    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
