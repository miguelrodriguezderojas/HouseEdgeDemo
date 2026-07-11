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
    private LayerMask placeMask;

    [SerializeField]
    private Transform previewParent;

    [SerializeField]
    private GameObject previewPrefab;

    private bool previewPlaced = false;

    private NewspaperArticle article;

    private BlackboardColumn currentPointedColumn;

    private bool placedInColumn = false;

    protected override void Awake()
    {
        base.Awake();
        CreatePreview();
    }

    private void Update()
    {
        if (!isHeld)
            return;

        if (article.Type == NewspaperArticleType.IncomingEvent)
        {
            TryHighlightColumn();
        }
        else
        {
            TryPlacePreview();
        }  
    }

    public void Interact(Player player)
    {
        if (isHeld)
            return;
        PickUpItem(player);
    }

    public void SetCutoutArticle(NewspaperArticle article)
    {
        this.article = article;
        headerText.text = article.Header;
        bodyText.text = article.Body;
    }

    public NewspaperArticle GetArticle()
    {
        return article;
    }

    public override void UseItem(Player player)
    {
        Ray ray = new(player.PlayerInteraction.GetCamera().transform.position, player.PlayerInteraction.GetCamera().transform.forward);

        bool placeFound = Physics.Raycast(ray, out RaycastHit hit, placeRange, placeMask);

        if (!placeFound)
            return;

        if (article.Type != NewspaperArticleType.IncomingEvent)
        {
            UnequipCutout(player);
            PlaceCutout(hit);
            UnplacePreview();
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
    }

    private void PlaceCutout(RaycastHit hit)
    {
        rb.isKinematic = true;
        rb.useGravity = false;

        ResetTransform();

        transform.position = hit.point;
        transform.forward = -hit.normal;
    }

    private void CreatePreview()
    {
        previewPrefab = Instantiate(previewPrefab);
        previewPrefab.transform.SetParent(transform, false);
        previewPrefab.transform.localPosition = Vector3.zero;
        previewPrefab.transform.localRotation = Quaternion.identity;
        previewPrefab.transform.localScale = Vector3.one;
        previewPrefab.SetActive(false);
    }

    private void TryPlacePreview()
    {
        Ray ray = new(Camera.main.transform.position, Camera.main.transform.forward);

        bool placeFound = Physics.Raycast(ray, out RaycastHit hit, placeRange, placeMask);

        if (placeFound)
        {
            PlacePreview(hit);
        }
        else
        {
            UnplacePreview();
        }
    }

    private void TryHighlightColumn()
    {
        if (article.Type != NewspaperArticleType.IncomingEvent)
            return;

        Ray ray = new(Camera.main.transform.position,Camera.main.transform.forward);

        BlackboardColumn pointedColumn = null;

        if (Physics.Raycast(ray, out RaycastHit hit, placeRange, placeMask))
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

    private void PlacePreview(RaycastHit hit)
    {
        previewPrefab.transform.SetParent(null);
        previewPrefab.transform.position = hit.point;
        previewPrefab.transform.rotation = Quaternion.identity;
        previewPrefab.transform.forward = -hit.normal;
        previewPrefab.transform.localScale = Vector3.one;
        previewPrefab.SetActive(true);
        previewPlaced = true;
    }

    private void UnplacePreview()
    {
        if (!previewPlaced)
            return;

        previewPrefab.transform.SetParent(transform);
        previewPrefab.transform.localPosition = Vector3.zero;
        previewPrefab.transform.localRotation = Quaternion.identity;
        previewPrefab.transform.localScale = Vector3.one;
        previewPrefab.SetActive(false);
        previewPlaced = true;
    }
}
