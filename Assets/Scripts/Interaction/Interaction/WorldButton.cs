using UnityEngine;
using UnityEngine.UI;

public class WorldButton : MonoBehaviour, IInteractable
{
    [SerializeField]
    private Button button;

    public bool CanInteract => true;

    public void Interact(Player player)
    {
        button.onClick.Invoke();
    }
}
