using UnityEngine;

public class SkinButton : MonoBehaviour
{
    /// <summary>Index of the skin in SwordSkinManager.skins array.</summary>
    public int skinIndex;

    /// <summary>Called by XR interaction or UI event to apply this skin.</summary>
    public void SelectSkin()
    {
        SwordSkinManager.Instance.ApplySkin(skinIndex);
    }
}
