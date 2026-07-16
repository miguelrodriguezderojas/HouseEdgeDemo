using UnityEngine;
using TMPro;

public class ArticleCutout : Holdable, IInteractable
{
    [SerializeField]
    private TextMeshProUGUI headerText;

    [SerializeField]
    private TextMeshProUGUI bodyText;

    public bool CanInteract => !isHeld && !placedInColumn;

    [SerializeField]
    private float placeRange = 2f;

    [SerializeField] 
    private LayerMask basePlaceMask;

    [SerializeField]
    private LayerMask incomingPlaceMask;

    private LayerMask currentPlaceMask;

    private NewspaperArticle article;

    private BlackboardColumn currentPointedColumn;

    private bool placedInColumn = false;

    private ItemPlacePreview placePreview;

    protected override void Awake()
    {
        base.Awake();

        placePreview = GetComponent<ItemPlacePreview>();

        currentPlaceMask = basePlaceMask;
    }

    private void Update()
    {
        if (!isHeld)
            return;

        if (article.Type == NewspaperArticleType.IncomingEvent)
        {
            TryHighlightColumn();
        }
    }

    public void Interact(Player player)
    {
        if (isHeld)
            return;
        PickUpItem(player);

        if (article == null)
            return;

        if (article.Type != NewspaperArticleType.IncomingEvent)
        {
            EnablePlacePreview();
        }
    }

    public void SetCutoutArticle(NewspaperArticle article)
    {
        this.article = article;
        headerText.text = article.Header;
        bodyText.text = article.Body;

        if(article.Type == NewspaperArticleType.IncomingEvent)
        {
            DisablePlacePreview();
            currentPlaceMask = incomingPlaceMask;
        }
    }

    public NewspaperArticle GetArticle()
    {
        return article;
    }

    public override void DropItem(Player player, Transform dropOrigin)
    {
        base.DropItem(player, dropOrigin);

        DisablePlacePreview();
    }

    public override void UseItem(Player player)
    {
        Ray ray = new(player.PlayerInteraction.GetCamera().transform.position, player.PlayerInteraction.GetCamera().transform.forward);

        bool placeFound = Physics.Raycast(ray, out RaycastHit hit, placeRange, currentPlaceMask);

        if (!placeFound)
            return;

        if (article.Type != NewspaperArticleType.IncomingEvent)
        {
            UnequipCutout(player);
            PlaceCutout(hit);
        }
        else
        {
            BlackboardColumn blackboardColumn = hit.collider.GetComponentInParent<BlackboardColumn>();

            if (blackboardColumn == null)
                return;

            if (!blackboardColumn.IsAvailable())
                return;

            if (article.RelatedEvent.HasAlreadyEnd())
                return;

            placedInColumn = true;
            UnequipCutout(player);
            blackboardColumn.PlaceCutout(this);
        }
     
    }

    private void UnequipCutout(Player player)
    {
        player.HeldController.UnequipItem(false);
        DisablePlacePreview();
    }

    private void PlaceCutout(RaycastHit hit)
    {
        rb.isKinematic = true;
        rb.useGravity = false;

        ResetTransform();

        transform.position = hit.point;
        transform.forward = -hit.normal;

        DisablePlacePreview();
    }

    private void TryHighlightColumn()
    {
        if (article.Type != NewspaperArticleType.IncomingEvent)
            return;

        Ray ray = new(Camera.main.transform.position,Camera.main.transform.forward);

        BlackboardColumn pointedColumn = null;

        if (Physics.Raycast(ray, out RaycastHit hit, placeRange, currentPlaceMask))
        {
            hit.collider.TryGetComponent(out pointedColumn);
        }

        if (pointedColumn == currentPointedColumn)
            return;

        if (currentPointedColumn != null)
            currentPointedColumn.DeactivateHighlight();

        currentPointedColumn = pointedColumn;

        if (currentPointedColumn != null)
            currentPointedColumn.ActivateHighlight();
    }

    private void EnablePlacePreview()
    {
        if (placePreview == null)
            return;

        placePreview.enabled = true;
    }

    private void DisablePlacePreview()
    {
        if (placePreview == null)
            return;

        placePreview.enabled = false;
    }
}
