using UnityEngine;
using TMPro;

public class ArticleCutout : Holdable, IInteractable
{
    [SerializeField]
    private TextMeshProUGUI headerText;

    [SerializeField]
    private TextMeshProUGUI bodyText;

    public bool CanInteract => !isHeld;

    [SerializeField]
    private float placeRange = 2f;

    [SerializeField] 
    private LayerMask placeMask;

    public void Interact(Player player)
    {
        if (isHeld)
            return;
        PickUpItem(player);
    }

    public void SetArticleCutoutContent(NewspaperArticle article)
    {
        headerText.text = article.Header;
        bodyText.text = article.Body;
    }

    public override void UseItem(Player player)
    {
        Ray ray = new(player.PlayerInteraction.GetCamera().transform.position, player.PlayerInteraction.GetCamera().transform.forward);

        bool placeFound = Physics.Raycast(ray, out RaycastHit hit, placeRange, placeMask);

        if (!placeFound)
            return;

        UnequipCutout(player);
        PlaceCutout(hit);
    }

    private void UnequipCutout(Player player)
    {
        player.HeldController.UnequipItem(false);
    }

    private void PlaceCutout(RaycastHit hit)
    {
        rb.isKinematic = true;
        rb.useGravity = false;

        ResetTransform();

        transform.position = hit.point;
        transform.forward = -hit.normal;
    }

}
