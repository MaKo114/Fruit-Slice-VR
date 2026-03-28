using UnityEngine;

public class SliceableObject : MonoBehaviour
{
    public bool hasBeenSliced = false;

    [Tooltip("Points awarded when this fruit is sliced.")]
    public int scoreValue = 1;

    /// <summary>
    /// Returns true if this object can still be sliced. Marks it as sliced on first call.
    /// </summary>
    public bool TryMarkSliced()
    {
        if (hasBeenSliced) return false;
        hasBeenSliced = true;
        return true;
    }
}
