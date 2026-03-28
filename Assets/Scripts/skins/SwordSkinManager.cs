using UnityEngine;

public class SwordSkinManager : MonoBehaviour
{
    public static SwordSkinManager Instance;

    [Header("Sword References")]
    public MeshFilter rightSwordFilter;
    public MeshRenderer rightSwordRenderer;
    public MeshFilter leftSwordFilter;
    public MeshRenderer leftSwordRenderer;

    [Header("Skin Display")]
    public SelectedSkinHighlight[] skinDisplays;

    [Header("Available Skins")]
    public SwordSkinData[] skins;

    private const string SavedSkinKey = "SelectedSkin";

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        int savedIndex = PlayerPrefs.GetInt(SavedSkinKey, 0);
        ApplySkin(savedIndex);
    }

    /// <summary>Applies a skin by index to both swords and saves the selection.</summary>
    public void ApplySkin(int index)
    {
        if (index < 0 || index >= skins.Length) return;

        SwordSkinData skin = skins[index];
        rightSwordFilter.sharedMesh = skin.mesh;
        rightSwordRenderer.sharedMaterials = skin.materials;
        leftSwordFilter.sharedMesh = skin.mesh;
        leftSwordRenderer.sharedMaterials = skin.materials;

        // �Ѿവ highlight
        for (int i = 0; i < skinDisplays.Length; i++)
        {
            if (skinDisplays[i] != null)
                skinDisplays[i].SetSelected(i == index);
        }

        PlayerPrefs.SetInt(SavedSkinKey, index);
        PlayerPrefs.Save();
    }
}
