using UnityEngine;
using UnityEngine.UI;

public class Mailbox : MonoBehaviour, IInteractable
{
    private Newspaper pendingNewspaper;

    public bool CanInteract => pendingNewspaper != null;

    [SerializeField]
    private Image AlertIcon;

    private void Awake()
    {
        AlertIcon.enabled = false;
    }

    public void Interact(Player player)
    {
        if(pendingNewspaper != null)
        {
            RetrieveNewspaper(player);
        }
    }

    private void RetrieveNewspaper(Player player)
    {
        pendingNewspaper.gameObject.SetActive(true);
        pendingNewspaper.Interact(player);

        pendingNewspaper = null;

        AlertIcon.enabled = false;
    }

    private void OnEnable()
    {
        TimeManager.Instance.OnDayStateChanged += SpawnNewspaper;
    }

    private void OnDisable()
    {
        TimeManager.Instance.OnDayStateChanged -= SpawnNewspaper;
    }

    private void SpawnNewspaper(DayState dayState)
    {
        if (dayState != DayState.Day) return;

        pendingNewspaper = NewspaperManager.Instance.SpawnNewspaper(transform);

        if (pendingNewspaper == null)
            return;

        pendingNewspaper.gameObject.SetActive(false);

        AlertIcon.enabled = true;
    }
}
