using UnityEngine;

public class SkinMenuButton : MonoBehaviour
{
    [Header("UI References")]
    public GameObject skinSelectorUI;
    public GameObject menuUI;

    /// <summary>Called by XR interaction to open the skin selector panel.</summary>
    public void OpenSkinSelector()
    {
        if (menuUI != null) menuUI.SetActive(false);
        if (skinSelectorUI != null) skinSelectorUI.SetActive(true);
    }
}
