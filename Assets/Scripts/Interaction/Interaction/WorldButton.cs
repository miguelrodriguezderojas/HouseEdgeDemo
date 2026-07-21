using UnityEngine;
using UnityEngine.UI;

public class WorldButton : MonoBehaviour, IInteractable
{
    [SerializeField]
    private Button button;

    public bool CanInteract => true;

    public void Interact(Player player)
    {
        if (!button.enabled)
            return;

        button.onClick.Invoke();
    }
}
