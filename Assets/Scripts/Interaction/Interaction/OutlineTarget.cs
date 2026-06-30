using UnityEngine;

[RequireComponent(typeof(Outline))]
public class OutlineTarget : MonoBehaviour, IHighlightable
{
    private Outline outline;

    private Holdable holdable;

    private void Awake()
    {
        outline = GetComponent<Outline>();
        outline.enabled = false;

        holdable = GetComponent<Holdable>();
    }

    public void Highlight(bool enabled)
    {
        //solo inhabilitamos el highlight si existe un componente holdable
        if(holdable != null)
        {
            //solo inhabilitamos el highlight si ya esta siendo agarrado
            if (holdable.isHeld)
                return;
        }

        //si no existe holdable o no esta siendo agarrado se enciende
        outline.enabled = enabled;
    }
}