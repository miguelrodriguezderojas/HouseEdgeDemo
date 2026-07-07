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

    [SerializeField]
    private Transform previewParent;

    [SerializeField]
    private GameObject previewPrefab;

    [SerializeField]
    private float previewRendersPerSecond = 10f;

    private float previewRenderDelay = 0f;
    private float previewRenderTimer = 0f;
    private bool previewPlaced = false;

    protected override void Awake()
    {
        base.Awake();
        previewRenderDelay = 1 / previewRendersPerSecond;
        CreatePreview();
    }

    private void Update()
    {
        if (!isHeld)
            return;
        TryPlacePreview();
    }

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
        UnplacePreview();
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
        previewPrefab.transform.SetParent(transform);
        previewPrefab.transform.localPosition = Vector3.zero;
        previewPrefab.transform.localRotation = Quaternion.identity;
        previewPrefab.SetActive(false);
    }

    private void TryPlacePreview()
    {
        previewRenderTimer += Time.deltaTime;

        if (previewRenderTimer < previewRenderDelay)
            return;

        previewRenderTimer -= previewRenderDelay;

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

    private void PlacePreview(RaycastHit hit)
    {
        previewPrefab.transform.SetParent(null);
        previewPrefab.transform.position = hit.point;
        previewPrefab.transform.rotation = Quaternion.identity;
        previewPrefab.transform.forward = -hit.normal;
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
        previewPrefab.SetActive(false);
        previewPlaced = true;
    }
}
