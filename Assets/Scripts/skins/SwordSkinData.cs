using UnityEngine;

[CreateAssetMenu(fileName = "SwordSkin", menuName = "Game/Sword Skin")]
public class SwordSkinData : ScriptableObject
{
    public string skinName;
    public Mesh mesh;
    public Material[] materials;
}
