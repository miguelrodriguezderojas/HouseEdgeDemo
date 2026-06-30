using UnityEngine;

public class OutlineTarget : MonoBehaviour, IHighlightable
{
    [SerializeField] private Outline outline;

    private void Awake()
    {
        outline.enabled = false;
    }

    public void Highlight(bool enabled)
    {
        outline.enabled = enabled;
    }
}